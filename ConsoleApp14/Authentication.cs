using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;

namespace ConsoleApp14
{
    public class AuthenticationService
    {
        private FileService<User> _fileService;
        private ILogger _logger;
        public AuthenticationService(ILogger logger)
        {
            _fileService = new FileService<User>("Data/users.json");
            _logger = logger;
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder result = new StringBuilder();
                foreach (byte b in hash)
                {
                    result.Append(b.ToString("x2"));
                }
                return result.ToString();
            }
        }
        public void Register(string username, string password,
            string role, Guid personId)
        {
            try
            {
                Validator.CheckUsername(username);
                Validator.CheckPassword(password);
                if (role != "Worker" && role != "Employer")
                    throw new ValidationException("Role duzgun deyil!");
                List<User> users = _fileService.DeserializeJson();
                bool usernameExists = users.Any(x =>
                    x.Username.Equals(username,
                    StringComparison.OrdinalIgnoreCase));
                if (usernameExists)
                    throw new ValidationException(
                        "Bu username artiq istifade olunur!");
                User user = new User();
                user.Username = username;
                user.PasswordHash = HashPassword(password);
                user.Role = role;
                user.PersonId = personId;
                user.IsActive = true;
                users.Add(user);
                _fileService.SerializeJson(users);
                _logger.Log("Register",
                    username + " qeydiyyatdan kecdi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Register", ex.Message);
                throw;
            }
        }
        public User Login(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    throw new AuthenticationException(
                        "Username ve password bos ola bilmez!");
                }
                List<User> users = _fileService.DeserializeJson();
                string passwordHash = HashPassword(password);
                User? user = users.FirstOrDefault(x =>
                    x.Username.Equals(username,
                    StringComparison.OrdinalIgnoreCase) &&
                    x.PasswordHash == passwordHash) ;
                if (user == null)
                    throw new AuthenticationException(
                        "Username ve ya password yanlisdir!");
                if (!user.IsActive)
                    throw new AuthenticationException(
                        "Bu hesab deaktiv edilib!");
                _logger.Log("Login",
                    username + " sisteme daxil oldu.");
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError("Login", ex.Message);
                throw;
            }
        }
    }
}

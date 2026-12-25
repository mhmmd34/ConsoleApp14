using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp14
{
    public class AdminService
    {
        private FileService<User> _fileService;
        private ILogger _logger;
        public AdminService(ILogger logger)
        {
            _fileService = new FileService<User>("Data/users.json");
            _logger = logger;
        }
        public List<User> GetAllUsers()
        {
            return _fileService.DeserializeJson();
        }
        public User GetUserById(Guid id)
        {
            List<User> users = _fileService.DeserializeJson();
            User? user = users.FirstOrDefault(x => x.Id == id);
            if (user == null)
                throw new ValidationException("Istifadeci tapilmadi!");
            return user;
        }
        public void DeactivateUser(Guid id)
        {
            try
            {
                List<User> users = _fileService.DeserializeJson();
                User? user = users.FirstOrDefault(x => x.Id == id);
                if (user == null)
                    throw new ValidationException("Istifadeci tapilmadi!");
                user.IsActive = false;
                _fileService.SerializeJson(users);
                _logger.Log("Deactivate User",
                    user.Username + " hesabı deaktiv edildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Deactivate User", ex.Message);
                throw;
            }
        }
        public void ActivateUser(Guid id)
        {
            try
            {
                List<User> users = _fileService.DeserializeJson();
                User? user = users.FirstOrDefault(x => x.Id == id);
                if (user == null)
                    throw new ValidationException("Istifadeci tapilmadi!");
                user.IsActive = true;
                _fileService.SerializeJson(users);
                _logger.Log("Activate User",
                    user.Username + " hesabı aktiv edildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Activate User", ex.Message);
                throw;
            }
        }
        public void DeleteUser(Guid id)
        {
            try
            {
                List<User> users = _fileService.DeserializeJson();
                User? user = users.FirstOrDefault(x => x.Id == id);
                if (user == null)
                    throw new ValidationException("Istifadeci tapilmadi!");
                users.Remove(user);
                _fileService.SerializeJson(users);
                _logger.Log("Delete User",
                    user.Username + " hesabı silindi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Delete User", ex.Message);
                throw;
            }
        }
        public void ShowStatistics()
        {
            List<User> users = _fileService.DeserializeJson();
            int workerCount = users.Count(x => x.Role == "Worker");
            int employerCount = users.Count(x => x.Role == "Employer");
            int adminCount = users.Count(x => x.Role == "Admin");
            int activeCount = users.Count(x => x.IsActive);
            int inactiveCount = users.Count(x => !x.IsActive);
            Console.WriteLine("----- SISTEM STATISTIKASI -----");
            Console.WriteLine("Worker sayi: " + workerCount);
            Console.WriteLine("Employer sayi: " + employerCount);
            Console.WriteLine("Admin sayi: " + adminCount);
            Console.WriteLine("Aktiv hesablar: " + activeCount);
            Console.WriteLine("Deaktiv hesablar: " + inactiveCount);
            Console.WriteLine("Umumi istifadeci: " + users.Count);
        }
    }
}

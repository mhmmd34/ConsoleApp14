using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp14
{
    public class Validator
    {
        public static void CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException("Ad ve ya soyad bos ola bilmez!");
            }
        }
        public static void CheckAge(int age)
        {
            if (age < 18 || age > 100)
            {
                throw new ValidationException("Yas 18-100 araliginda olmalidir!");
            }
        }
        public static void CheckPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ValidationException("Telefon nomresi bos ola bilmez!");
            }

            if (phone.Length < 9)
            {
                throw new ValidationException("Telefon nomresi duzgun deyil!");
            }
        }
        public static void CheckUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ValidationException("Username bos ola bilmez!");
            }
            if (username.Length < 4)
            {
                throw new ValidationException("Username minimum 4 simvol olmalidir!");
            }
        }
        public static void CheckPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                throw new ValidationException("Password minimum 6 simvol olmalidir!");
            }
        }
    }
}

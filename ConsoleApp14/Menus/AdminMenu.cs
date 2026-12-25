using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public class AdminMenu
    {
        private AdminService _adminService;
        public AdminMenu(AdminService adminService)
        {
            _adminService = adminService;
        }
        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("          ADMIN PANEL");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Butun istifadecileri goster");
                Console.WriteLine("2. ID ile istifadeci axtar");
                Console.WriteLine("3. Hesabi deaktiv et");
                Console.WriteLine("4. Hesabi aktiv et");
                Console.WriteLine("5. Istifadecini sil");
                Console.WriteLine("6. Sistem statistikasi");
                Console.WriteLine("0. Logout");
                Console.WriteLine("==============================");
                int choice = ConsoleHelper.ReadInt("Seciminiz: ");
                if (choice == 0)
                    return;
                try
                {
                    if (choice == 1)
                    {
                        ShowAllUsers();
                    }
                    else if (choice == 2)
                    {
                        SearchUser();
                    }
                    else if (choice == 3)
                    {
                        DeactivateUser();
                    }
                    else if (choice == 4)
                    {
                        ActivateUser();
                    }
                    else if (choice == 5)
                    {
                        DeleteUser();
                    }
                    else if (choice == 6)
                    {
                        _adminService.ShowStatistics();
                    }
                    else
                    {
                        Console.WriteLine("Yanlis secim!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Xeta: " + ex.Message);
                }
                ConsoleHelper.PressEnter();
            }
        }
        private void ShowAllUsers()
        {
            var users = _adminService.GetAllUsers();
            Console.WriteLine();
            Console.WriteLine("----- BUTUN ISTIFADECILER -----");
            if (users.Count == 0)
            {
                Console.WriteLine("Sistemde istifadeci yoxdur.");
                return;
            }
            foreach (User user in users)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine("ID: " + user.Id);
                Console.WriteLine("Username: " + user.Username);
                Console.WriteLine("Role: " + user.Role);
                Console.WriteLine("Person ID: " + user.PersonId);
                Console.WriteLine("Status: " +
                    (user.IsActive ? "Aktiv" : "Deaktiv"));
            }
        }
        private void SearchUser()
        {
            Guid id = ConsoleHelper.ReadGuid("Istifadeci ID: ");
            User user = _adminService.GetUserById(id);
            Console.WriteLine();
            Console.WriteLine("ID: " + user.Id);
            Console.WriteLine("Username: " + user.Username);
            Console.WriteLine("Role: " + user.Role);
            Console.WriteLine("Person ID: " + user.PersonId);
            Console.WriteLine("Status: " +
                (user.IsActive ? "Aktiv" : "Deaktiv"));
        }
        private void DeactivateUser()
        {
            Guid id = ConsoleHelper.ReadGuid("Istifadeci ID: ");
            _adminService.DeactivateUser(id);
            Console.WriteLine("Hesab deaktiv edildi!");
        }
        private void ActivateUser()
        {
            Guid id = ConsoleHelper.ReadGuid("Istifadeci ID: ");
            _adminService.ActivateUser(id);
            Console.WriteLine("Hesab aktiv edildi!");
        }
        private void DeleteUser()
        {
            Guid id = ConsoleHelper.ReadGuid("Istifadeci ID: ");
            Console.Write("Silmek istediyinize eminsiniz? (yes/no): ");
            string? answer = Console.ReadLine();
            if (answer?.ToLower() == "yes")
            {
                _adminService.DeleteUser(id);
                Console.WriteLine("Istifadeci silindi!");
            }
            else
            {
                Console.WriteLine("Emeliyyat legv edildi.");
            }
        }
    }
}

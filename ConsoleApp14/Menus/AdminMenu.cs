using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public class AdminMenu
    {
        private AdminService _adminService;
        private WorkerService _workerService;
        private EmployerService _employerService;
        private PersonService _personService;
        public AdminMenu(
            AdminService adminService,
            WorkerService workerService,
            EmployerService employerService,
            PersonService personService)
        {
            _adminService = adminService;
            _workerService = workerService;
            _employerService = employerService;
            _personService = personService;
        }
        public void Show()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("===== ADMIN PANEL =====");
                Console.WriteLine("1. Butun istifadeciler");
                Console.WriteLine("2. Butun isci ve ise goturenler");
                Console.WriteLine("3. Istifadeci axtar");
                Console.WriteLine("4. Istifadecini deaktiv et");
                Console.WriteLine("5. Istifadecini aktiv et");
                Console.WriteLine("6. Istifadecini sil");
                Console.WriteLine("7. Statistika");
                Console.WriteLine("0. Cixis");
                int choice = ConsoleHelper.ReadInt("Seciminiz: ");
                if (choice == 1)
                {
                    ShowAllUsers();
                }
                else if (choice == 2)
                {
                    ShowAllPeople();
                }
                else if (choice == 3)
                {
                    SearchUser();
                }
                else if (choice == 4)
                {
                    DeactivateUser();
                }
                else if (choice == 5)
                {
                    ActivateUser();
                }
                else if (choice == 6)
                {
                    DeleteUser();
                }
                else if (choice == 7)
                {
                    _adminService.ShowStatistics();
                    ConsoleHelper.PressEnter();
                }
                else if (choice == 0)
                {
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine("Yanlis secim!");
                    ConsoleHelper.PressEnter();
                }
            }
        }
        private void ShowAllUsers()
        {
            Console.Clear();
            List<User> users = _adminService.GetAllUsers();
            if (users.Count == 0)
            {
                Console.WriteLine("Istifadeci yoxdur!");
            }
            else
            {
                foreach (User user in users)
                {
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("ID: " + user.Id);
                    Console.WriteLine("Username: " + user.Username);
                    Console.WriteLine("Role: " + user.Role);
                    Console.WriteLine("Aktivdir: " + user.IsActive);
                }
            }
            ConsoleHelper.PressEnter();
        }
        private void ShowAllPeople()
        {
            Console.Clear();
            List<Person> people = new List<Person>();
            List<Worker> workers = _workerService.GetAll();
            List<Employer> employers = _employerService.GetAll();
            foreach (Worker worker in workers)
            {
                people.Add(worker);
            }
            foreach (Employer employer in employers)
            {
                people.Add(employer);
            }
            _personService.ShowPeople(people);

            ConsoleHelper.PressEnter();
        }
        private void SearchUser()
        {
            Console.Clear();
            string username = ConsoleHelper.ReadString("Username daxil edin: ");
            List<User> users = _adminService.GetAllUsers();
            List<User> result = users
                .Where(x => x.Username.Contains(
                    username, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (result.Count == 0)
            {
                Console.WriteLine("Istifadeci tapilmadi!");
            }
            else
            {
                foreach (User user in result)
                {
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("Username: " + user.Username);
                    Console.WriteLine("Role: " + user.Role);
                    Console.WriteLine("Aktivdir: " + user.IsActive);
                }
            }
            ConsoleHelper.PressEnter();
        }
        private void DeactivateUser()
        {
            Console.Clear();
            Guid id = ConsoleHelper.ReadGuid("User ID: ");
            _adminService.DeactivateUser(id);
            Console.WriteLine("Emeliyyat tamamlandi!");
            ConsoleHelper.PressEnter();
        }
        private void ActivateUser()
        {
            Console.Clear();
            Guid id = ConsoleHelper.ReadGuid("User ID: ");
            _adminService.ActivateUser(id);
            Console.WriteLine("Emeliyyat tamamlandi!");
            ConsoleHelper.PressEnter();
        }
        private void DeleteUser()
        {
            Console.Clear();
            Guid id = ConsoleHelper.ReadGuid("User ID: ");
            _adminService.DeleteUser(id);
            Console.WriteLine("Emeliyyat tamamlandi!");
            ConsoleHelper.PressEnter();
        }
    }
}

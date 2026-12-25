using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public class RegisterMenu
    {
        private WorkerService _workerService;
        private EmployerService _employerService;
        private AuthenticationService _authService;
        public RegisterMenu(
            WorkerService workerService,
            EmployerService employerService,
            AuthenticationService authService)
        {
            _workerService = workerService;
            _employerService = employerService;
            _authService = authService;
        }
        public void Show()
        {
            Console.Clear();
            Console.WriteLine("==============================");
            Console.WriteLine("       REGISTRATION");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Worker");
            Console.WriteLine("2. Employer");
            Console.WriteLine("0. Back");
            Console.WriteLine("==============================");
            int choice = ConsoleHelper.ReadInt("Seciminiz: ");
            if (choice == 0)
                return;
            if (choice != 1 && choice != 2)
            {
                Console.WriteLine("Yanlis secim!");
                ConsoleHelper.PressEnter();
                return;
            }
            try
            {
                string name = ConsoleHelper.ReadString("Ad: ");
                string surname = ConsoleHelper.ReadString("Soyad: ");
                string city = ConsoleHelper.ReadString("Seher: ");
                string phone = ConsoleHelper.ReadString("Telefon: ");
                int age = ConsoleHelper.ReadInt("Yas: ");
                Console.WriteLine();
                string username = ConsoleHelper.ReadString("Username: ");
                string password = ConsoleHelper.ReadString("Password: ");
                if (choice == 1)
                {
                    Worker worker = new Worker();
                    worker.Name = name;
                    worker.Surname = surname;
                    worker.City = city;
                    worker.Phone = phone;
                    worker.Age = age;
                    _workerService.Add(worker);
                    _authService.Register(
                        username,
                        password,
                        "Worker",
                        worker.Id
                    );
                }
                else if (choice == 2)
                {
                    Employer employer = new Employer();
                    employer.Name = name;
                    employer.Surname = surname;
                    employer.City = city;
                    employer.Phone = phone;
                    employer.Age = age;
                    _employerService.Add(employer);
                    _authService.Register(
                        username,
                        password,
                        "Employer",
                        employer.Id
                    );
                }
                Console.WriteLine();
                Console.WriteLine("Qeydiyyat ugurla tamamlandi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Xeta: " + ex.Message);
            }
            ConsoleHelper.PressEnter();
        }
    }
}

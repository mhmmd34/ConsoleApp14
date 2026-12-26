using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public class LoginMenu
    {
        private AuthenticationService _authenticationService;
        private RegisterMenu _registerMenu;
        public LoginMenu(
            AuthenticationService authenticationService,
            RegisterMenu registerMenu)
        {
            _authenticationService = authenticationService;
            _registerMenu = registerMenu;
        }
        public User Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== IS ELANI SISTEMI =====");
                Console.WriteLine("1. Daxil ol");
                Console.WriteLine("2. Qeydiyyatdan kec");
                Console.WriteLine("0. Proqramdan cix");
                int choice = ConsoleHelper.ReadInt("Seciminiz: ");
                if (choice == 1)
                {
                    try
                    {
                        Console.Write("Username: ");
                        string? username = Console.ReadLine();
                        Console.Write("Password: ");
                        string? password = Console.ReadLine();
                        User user = _authenticationService.Login(
                            username, password);
                        if (user != null)
                        {
                            Console.WriteLine("Giris ugurludur!");
                            ConsoleHelper.PressEnter();
                            return user;
                        }
                        Console.WriteLine("Username ve ya password yanlisdir!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Xeta: " + ex.Message);
                    }
                    ConsoleHelper.PressEnter();
                }
                else if (choice == 2)
                {
                    _registerMenu.Show();
                }
                else if (choice == 0)
                {
                    return null;
                }
                else
                {
                    Console.WriteLine("Yanlis secim!");
                    ConsoleHelper.PressEnter();
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public class LoginMenu
    {
        private AuthenticationService _authService;
        public LoginMenu(AuthenticationService authService)
        {
            _authService = authService;
        }
        public User? Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("       JOB PORTAL SYSTEM");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Login");
                Console.WriteLine("0. Exit");
                Console.WriteLine("==============================");
                int choice = ConsoleHelper.ReadInt("Seciminiz: ");
                if (choice == 0)
                {
                    return null;
                }
                if (choice == 1)
                {
                    try
                    {
                        string username = ConsoleHelper.ReadString(
                            "Username: ");
                        string password = ConsoleHelper.ReadString(
                            "Password: ");
                        User user = _authService.Login(
                            username, password);
                        Console.WriteLine();
                        Console.WriteLine("Sisteme ugurla daxil oldunuz!");
                        ConsoleHelper.PressEnter();
                        return user;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Xeta: " + ex.Message);
                        ConsoleHelper.PressEnter();
                    }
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

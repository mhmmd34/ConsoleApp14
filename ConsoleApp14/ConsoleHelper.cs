using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class ConsoleHelper
    {
        public static string ReadString(string message)
        {
            Console.Write(message);
            string? value = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Bu xana bos ola bilmez!");
                Console.Write(message);
                value = Console.ReadLine();
            }
            return value;
        }
        public static int ReadInt(string message)
        {
            int number;
            bool isCorrect = false;
            do
            {
                Console.Write(message);
                isCorrect = int.TryParse(Console.ReadLine(), out number);
                if (!isCorrect)
                    Console.WriteLine("Duzgun reqem daxil edin!");
            } while (!isCorrect);
            return number;
        }
        public static double ReadDouble(string message)
        {
            double number;
            bool isCorrect = false;
            do
            {
                Console.Write(message);
                isCorrect = double.TryParse(Console.ReadLine(), out number);
                if (!isCorrect)
                    Console.WriteLine("Duzgun eded daxil edin!");
            } while (!isCorrect);
            return number;
        }
        public static Guid ReadGuid(string message)
        {
            Guid id;
            bool isCorrect = false;
            do
            {
                Console.Write(message);
                isCorrect = Guid.TryParse(Console.ReadLine(), out id);
                if (!isCorrect)
                    Console.WriteLine("Duzgun ID daxil edin!");
            } while (!isCorrect);
            return id;
        }
        public static void PressEnter()
        {
            Console.WriteLine();
            Console.WriteLine("Davam etmek ucun Enter basin...");
            Console.ReadLine();
        }
    }
}

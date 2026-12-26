using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public abstract class Person
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public int Age { get; set; }
        protected Person()
        {
            Id = Guid.NewGuid();
        }
        protected Person(string name,string surname,string city,string phone, int age)
        {
            Id = Guid.NewGuid();
            Name = name;
            Surname = surname;
            City = city;
            Phone = phone;
            Age = age;
        }
        public virtual void ShowInformation()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Ad: " + Name);
            Console.WriteLine("Soyad: " + Surname);
            Console.WriteLine("Seher: " + City);
            Console.WriteLine("Telefon: " + Phone);
            Console.WriteLine("Yas: " + Age);
        }
    }
}

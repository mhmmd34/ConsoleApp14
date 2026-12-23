using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Worker : Person
    {
        public List<CV> CVs { get; set; }
        public Worker()
        {
            CVs = new List<CV>();
        }
        public Worker(string name, string surname, string city, string phone, int age)
            : base(name, surname, city, phone, age)
        {
            CVs = new List<CV>();
        }
    }
}

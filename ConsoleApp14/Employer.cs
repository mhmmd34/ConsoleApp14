using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Employer : Person
    {
        public List<Vacancy> Vacancies { get; set; }
        public Employer()
        {
            Vacancies = new List<Vacancy>();
        }
        public Employer( string name, string surname, string city, string phone, int age) : base(name, surname, city, phone, age)
        {
            Vacancies = new List<Vacancy>();
        }
        public override void ShowInformation()
        {
            Console.WriteLine("===== ISHE GOTUREN MELUMATLARI =====");
            base.ShowInformation();
            Console.WriteLine("Vakansiya sayi: " + Vacancies.Count);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class PersonService
    {
        public void ShowPeople(List<Person> people)
        {
            Console.WriteLine("===== BUTUN ISTIFADECHILER =====");
            if (people == null || people.Count == 0)
            {
                Console.WriteLine("Istifadeci tapilmadi!");
                return;
            }
            foreach (Person person in people)
            {
                Console.WriteLine("----------------------------");

                person.ShowInformation();
            }
        }
        public void ShowSinglePerson(Person person)
        {
            if (person == null)
            {
                Console.WriteLine("Istifadeci tapilmadi!");
                return;
            }
            person.ShowInformation();
        }
    }
}

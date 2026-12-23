using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Company
    {
        public string? Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Company()
        {
        }
        public Company(string name, DateTime startDate, DateTime endDate)
        {
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}

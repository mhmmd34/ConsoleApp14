using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Vacancy
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Specialty { get; set; }
        public double Salary { get; set; }
        public string? City { get; set; }
        public int RequiredExperience { get; set; }
        public List<string> RequiredSkills { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsActive { get; set; }
        public Guid EmployerId { get; set; }
        public Vacancy()
        {
            Id = Guid.NewGuid();
            RequiredSkills = new List<string>();
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Application
    {
        public Guid Id { get; set; }
        public Guid WorkerId { get; set; }
        public Guid EmployerId { get; set; }
        public Guid VacancyId { get; set; }
        public Guid CVId { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string? Status { get; set; }
        public Application()
        {
            Id = Guid.NewGuid();
            ApplicationDate = DateTime.Now;
            Status = "Pending";
        }
    }
}

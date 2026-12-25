using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Log
    {
        public Guid Id { get; set; }
        public string? Action { get; set; }
        public string? Message { get; set; }
        public string? Type { get; set; }
        public DateTime Date { get; set; }
        public Log()
        {
            Id = Guid.NewGuid();
            Date = DateTime.Now;
        }
    }
}

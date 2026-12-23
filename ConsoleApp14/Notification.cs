using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Notification
    {
        public Guid Id { get; set; }
        public Guid ReceiverId { get; set; }
        public string? Message { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsRead { get; set; }
        public Notification()
        {
            Id = Guid.NewGuid();
            CreatedDate = DateTime.Now;
            IsRead = false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class User
    {
        public Guid Id { get; set; }
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public string? Role { get; set; }
        public Guid PersonId { get; set; }
        public bool IsActive { get; set; }
        public User()
        {
            Id = Guid.NewGuid();
            IsActive = true;
        }
    }
}

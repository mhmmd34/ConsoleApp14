using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Skill
    {
        public string? Name { get; set; }
        public int Level { get; set; }
        public Skill()
        {
        }
        public Skill(string name, int level)
        {
            Name = name;
            Level = level;
        }
    }
}

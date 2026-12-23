using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class Language
    {
        public string? Name { get; set; }
        public string? Level { get; set; }
        public Language()
        {
        }
        public Language(string name, string level)
        {
            Name = name;
            Level = level;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class FileException : MyException
    {
        public FileException(string message) : base(message)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class IdGenerator
    {
        public static Guid GenerateId()
        {
            return Guid.NewGuid();
        }
    }
}

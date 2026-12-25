using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public interface ILogger
    {
        void Log(string action, string message);
        void LogError(string action, string message);
    }
}

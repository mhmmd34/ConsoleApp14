using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public class ApplicationEventArgs : EventArgs
    {
        public Application Application { get; set; }
        public ApplicationEventArgs(Application application)
        {
            Application = application;
        }
    }
}

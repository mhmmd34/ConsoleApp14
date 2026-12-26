using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public delegate void ApplicationCreatedEventHandler(
        object sender,
        ApplicationEventArgs e);
    public class ApplicationEventService
    {       
        public event ApplicationCreatedEventHandler ApplicationCreated;
        public void OnApplicationCreated(Application application)
        {
            if (ApplicationCreated != null)
            {
                ApplicationCreated(
                    this,
                    new ApplicationEventArgs(application));
            }
        }
    }
}

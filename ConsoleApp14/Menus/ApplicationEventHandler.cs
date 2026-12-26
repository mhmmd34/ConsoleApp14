using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14.Menus
{
    public class ApplicationEventHandler
    {
        private NotificationService _notificationService;
        private ILogger _logger;
        public ApplicationEventHandler(
            NotificationService notificationService,
            ILogger logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }
        public void Subscribe(ApplicationEventService eventService)
        {
            eventService.ApplicationCreated += OnApplicationCreated;
        }
        private void OnApplicationCreated(
            object sender,
            ApplicationEventArgs e)
        {
            Application application = e.Application;
            _notificationService.SendNotification(
                application.EmployerId,
                "Yeni vakansiya muracieti daxil oldu!");
            _logger.Log(
                "New Application",
                "Yeni muraciet yaradildi. Application ID: "
                + application.Id);
            Console.WriteLine(
                "Ishe goturene bildiris gonderildi!");
        }
    }
}

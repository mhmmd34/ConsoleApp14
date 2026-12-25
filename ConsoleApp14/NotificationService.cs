using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp14
{
    public class NotificationService : INotification
    {
        private FileService<Notification> _fileService;
        private ILogger _logger;
        public NotificationService(ILogger logger)
        {
            _fileService = new FileService<Notification>("Data/notifications.json");
            _logger = logger;
        }
        public void SendNotification(Guid receiverId, string message)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(message))
                    throw new ValidationException(
                        "Bildiris metni bos ola bilmez!");
                List<Notification> notifications =
                    _fileService.DeserializeJson();
                Notification notification = new Notification();
                notification.ReceiverId = receiverId;
                notification.Message = message;
                notification.CreatedDate = DateTime.Now;
                notification.IsRead = false;
                notifications.Add(notification);
                _fileService.SerializeJson(notifications);
                _logger.Log("Notification Send",
                    "Yeni bildiris gonderildi. Receiver ID: " + receiverId);
            }
            catch (Exception ex)
            {
                _logger.LogError("Notification Send", ex.Message);
                throw;
            }
        }
        public List<Notification> GetNotifications(Guid receiverId)
        {
            List<Notification> notifications =
                _fileService.DeserializeJson();
            return notifications.Where(x =>
                x.ReceiverId == receiverId
            ).ToList();
        }
        public void MarkAsRead(Guid notificationId)
        {
            try
            {
                List<Notification> notifications =
                    _fileService.DeserializeJson();
                Notification? notification = notifications.FirstOrDefault(
                    x => x.Id == notificationId);
                if (notification == null)
                    throw new ValidationException("Bildiris tapilmadi!");
                notification.IsRead = true;
                _fileService.SerializeJson(notifications);
                _logger.Log("Notification Read",
                    "Bildiris oxunmus kimi isare edildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Notification Read", ex.Message);
                throw;
            }
        }
        public int GetUnreadCount(Guid receiverId)
        {
            List<Notification> notifications =
                _fileService.DeserializeJson();
            return notifications.Count(x =>
                x.ReceiverId == receiverId && !x.IsRead);
        }
    }
}

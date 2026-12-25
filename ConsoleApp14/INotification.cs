using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public interface INotification
    {
        void SendNotification(Guid receiverId, string message);
        List<Notification> GetNotifications(Guid receiverId);
        void MarkAsRead(Guid notificationId);
        int GetUnreadCount(Guid receiverId);
    }
}

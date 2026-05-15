using Models;
using Interfaces;
namespace NotificationSenders;

// Email service which implements the INotificationSender is responsible for sending emails.
public class EmailNotificationSender : INotificationSender
{
    public void SendNotification(User user, Notification notification)
    {
        Console.WriteLine($"Sending notification to {user.Email}");
        Console.WriteLine($"Message: {notification.Message}");
        Console.WriteLine("Sending the message through Email Service");
    }
}
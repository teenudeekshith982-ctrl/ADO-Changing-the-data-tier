using Interfaces;
using Models;
namespace NotificationSenders;


//Sms service which implements the InotificationSender and responsible for sending the sms.
public class SmsNotificationSender : INotificationSender
{
    public void SendNotification(User user, Notification notification)
    {
        Console.WriteLine($"Sending notification to +91 {user.Phone}");
        Console.WriteLine($"Message: {notification.Message}");
        Console.WriteLine("Sending the message through SMS Service");
        
    }
}
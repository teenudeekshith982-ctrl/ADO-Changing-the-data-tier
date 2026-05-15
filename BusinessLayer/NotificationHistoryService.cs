using Models;
using DataAccessLayer;

namespace BusinessLayer;

// NotificationService class is responsible for the storing the messages 
public class NotificationHistoryService
{
    private  NotificationRepository _notifications =
        new NotificationRepository();

    public List<Notification> messages;
    
    
    // method to view all the email notifications sent.
    public void GetEmailNotifications()
    {
        messages =  _notifications
            .GetNotifications()
            .Where(n => n.MessageType == "Email")
            .ToList();

        if (messages.Count == 0)
        {
            Console.WriteLine("Inbox is Empty.");
            return;
        }
        Console.WriteLine("----- Inbox ----- ");
        int count = 1;
        foreach (var notification in messages)
        {
            Console.WriteLine($"\n Email{count}:");
            Console.WriteLine($"\n Message : {notification.Message}");
            Console.WriteLine($"\n SentDate : {notification.SentDate}");
            count++;
        }
        
    }

    // method to view all the sms notifications sent.
    public void GetSmsNotifications()
    {
        messages =  _notifications
            .GetNotifications()
            .Where(n => n.MessageType == "Sms")
            .ToList();
        if (messages.Count == 0)
        {
            Console.WriteLine("Messagebox is Empty.");
            return;
        }
        
        int count = 1;
        Console.WriteLine("----- Messagebox ----- ");
        foreach (var notification in messages)
        {
            Console.WriteLine($"\n Message{count}:");
            Console.WriteLine($"\n Message : {notification.Message}");
            Console.WriteLine($"\n SentDate : {notification.SentDate}");
            count++;
        }
    }
}
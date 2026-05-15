using Models;
using Interfaces;
using DataAccessLayer;

namespace BusinessLayer;


// Notification service is responsible to choose the service based on the user choice.
// and sms will be sent based on that service
public class NotificationService
{
    private  NotificationRepository _notifications = new();
    private INotificationSender _sender;

    public NotificationService(INotificationSender sender)
    {
        _sender = sender;
    }
    
    //Notify method checks the message validation and throws any exception
    //if the message is invalid before sending.

    public void Notify(User user, Notification notification)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        if (notification == null)
            throw new ArgumentNullException(nameof(notification));
        
        // Handling the message exceptions 
        if (string.IsNullOrWhiteSpace(notification.Message) ||
            notification.Message.Length < 5 ||
            (notification.MessageType == "Sms" && notification.Message.Length > 160))
        {
            throw new InvalidMessageException(notification);
        }
        
        // saving the message after sending the notification. 
        _sender.SendNotification(user, notification);
        _notifications.SaveNotification(notification);
    }
}
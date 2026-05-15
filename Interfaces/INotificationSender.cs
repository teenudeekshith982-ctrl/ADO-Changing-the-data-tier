using Models;
namespace Interfaces;

// Any service like whatsapp or in future if a new service is added it should implement this interface.
public interface INotificationSender
{
    public void SendNotification( User user, Notification notification);
}
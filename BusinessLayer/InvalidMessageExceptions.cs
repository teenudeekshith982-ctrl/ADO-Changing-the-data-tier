using Models;

namespace BusinessLayer;

// here it handles all the exceptions realted to the messages.
public class InvalidMessageException : Exception
{
    public InvalidMessageException(Notification notification)
        : base(GetMessage(notification))
    {
    }

    private static string GetMessage(Notification notification)
    {
        if (string.IsNullOrWhiteSpace(notification.Message))
            return "The message cannot be empty.";

        if (notification.Message.Length < 5)
            return "The message is too short. Please enter a detailed message.";

        if (notification.MessageType == "Sms" &&
            notification.Message.Length > 160)
            return "The SMS message should not be longer than 160 characters.";

        return "Message is invalid.";
    }
}
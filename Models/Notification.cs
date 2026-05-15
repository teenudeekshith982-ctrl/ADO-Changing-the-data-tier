namespace Models;

/* Notification Model and this time I created new attribute MessageType
 so i can differentiate which is an email and sms. */
public class Notification
{
    public int MessageId { get; set; }
    public string Message { get; set; } = string.Empty;
    
    public string MessageType { get; set; } = string.Empty;
    public DateTime SentDate { get; set; }
    
    public int UserId { get; set; }
}
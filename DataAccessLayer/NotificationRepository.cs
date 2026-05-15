using Models;
using Npgsql;

namespace DataAccessLayer;

// Repository for Messages table
public class NotificationRepository
{
    private readonly DbConnection _dbConnection;

    public NotificationRepository()
    {
        _dbConnection = new DbConnection();
    }

    // SAVE MESSAGE
    public void SaveNotification(Notification notification)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = @"
            INSERT INTO messages 
            (message, messageType, sentdate, userid)
            VALUES
            (@message, @messageType, @sentDate, @userid);
        ";

        using var cmd = new NpgsqlCommand(query, conn);

        cmd.Parameters.AddWithValue("@message", notification.Message);
        cmd.Parameters.AddWithValue("@messageType", notification.MessageType);
        cmd.Parameters.AddWithValue("@sentDate", notification.SentDate);
        cmd.Parameters.AddWithValue("@userid", notification.UserId);

        cmd.ExecuteNonQuery();
    }

    // GET ALL MESSAGES
    public List<Notification> GetNotifications()
    {
        List<Notification> notifications = new List<Notification>();

        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = "SELECT * FROM messages";

        using var cmd = new NpgsqlCommand(query, conn);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Notification notification = new Notification()
            {
                MessageId = Convert.ToInt32(reader["messageid"]),
                Message = reader["message"].ToString(),
                MessageType = reader["messagetype"].ToString(),
                SentDate = Convert.ToDateTime(reader["sentdate"]),
                UserId = Convert.ToInt32(reader["userid"])
            };

            notifications.Add(notification);
        }

        return notifications;
    }
}
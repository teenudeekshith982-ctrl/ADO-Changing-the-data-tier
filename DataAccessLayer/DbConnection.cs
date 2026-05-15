using Npgsql;

namespace DataAccessLayer;
public class DbConnection
{
    private readonly string _connectionString = "host=localhost;port=5432;database=NotificationDB;username=postgres;password=******;";
    

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}
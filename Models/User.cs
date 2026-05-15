namespace Models;

// user model
public class User
{
    public int UserId { get; set; }
    public  string Name { get; set; } = string.Empty;
    public  string Email { get; set; }  = string.Empty;
    public  string Phone { get; set; }  = string.Empty;
    
    public override string ToString()
    {
        return $"\n UserId: {UserId}\n Name: {Name}\n Email: {Email}\n Phone: {Phone}";
    }
}
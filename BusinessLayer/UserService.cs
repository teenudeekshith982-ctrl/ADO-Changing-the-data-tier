namespace BusinessLayer;
using Models;
using System.Text.RegularExpressions;
using DataAccessLayer;


// User service class is responsible for all the business logics and validations related to the users.
public class UserService
{
    private  UserRepository _userRepository;
    
    public UserService()
    {
        _userRepository = new UserRepository();
    }
    
    
    public User? CreateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Phone) ||  (!Regex.IsMatch(user.Phone, @"^\d{10}$")))
        {
            throw new InvalidPhoneException(user);
        }
        
        if(string.IsNullOrWhiteSpace(user.Email) || !Regex.IsMatch(user.Email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
        {
            throw new InvalidEmailException(user);
        }

        // Business rule: duplicate email check
        if (_userRepository.GetUserByEmail(user.Email) != null)
        {
            Console.WriteLine("Email already exists");
            return null;
        }

        // Business rule: duplicate phone check
        if (_userRepository.GetUserByPhone(user.Phone) != null)
        {
            Console.WriteLine("Phone already exists");
            return null;
        }

        return _userRepository.Create(user);
    }

    
    public User? GetUser(int id)
    {
        if (id<=0)
        {
            Console.WriteLine("Invalid Id");
            return null;
        }

        return _userRepository.GetUser(id);
    }
    

    
    public List<User> GetUsers()
    {
        if (_userRepository.GetUsers().Count == 0)
        {
            Console.WriteLine("No users found");
        }
        return _userRepository.GetUsers();
    }
    
    
    public User? DeleteUser(int id)
    {
        if (id<=0)
        {
            Console.WriteLine("Invalid Id");
            return null;
        }

        return _userRepository.Delete(id);
    }

    
   
    public User? UpdateUser(int id, User user)
    {   
        if (string.IsNullOrWhiteSpace(user.Phone) ||  (!Regex.IsMatch(user.Phone, @"^\d{10}$")))
        {
            throw new InvalidPhoneException(user);
        }
        
        if(string.IsNullOrWhiteSpace(user.Email) || !Regex.IsMatch(user.Email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
        {
            throw new InvalidEmailException(user);
        }
        
        if (_userRepository.GetUser(id) == null)
        {
            Console.WriteLine("User not found");
            return null;
        }

        user.UserId = id;
        return _userRepository.Update(id, user);
    }
  

    public User? GetByEmail(string email)
    {
        return _userRepository.GetUserByEmail(email);
    }

    public User? GetByPhone(string phone)
    {
        return _userRepository.GetUserByPhone(phone);
    }
    
}
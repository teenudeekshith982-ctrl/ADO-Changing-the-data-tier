using System.Text.RegularExpressions;
using Models;

namespace BusinessLayer;

// this is a business layer and here it handles all the exceptions related to emails.
public class InvalidEmailException : Exception
{
    public InvalidEmailException(User user)
        : base(GetErrorMessage(user))
    {
    }

    private static string GetErrorMessage(User user)
    {
        if (user == null)
            return "User cannot be null.";
        
        
        if (string.IsNullOrWhiteSpace(user.Email))
            return "Email cannot be empty.";

        else if (!Regex.IsMatch(user.Email,
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
        {
            return $"{user.Email} is invalid email format.";
        }

        return "Invalid user data.";
    }
}
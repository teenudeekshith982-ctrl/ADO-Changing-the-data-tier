using System.Text.RegularExpressions;

namespace BusinessLayer;
using Models;
using System.Text.RegularExpressions;

// here it handles all the exceptions related to the phonenumber.
public class InvalidPhoneException : Exception
{
    public InvalidPhoneException(User user) : base(GetMessage(user))
    {
        
    }

    private static string GetMessage(User user)
    {
        
        if (string.IsNullOrWhiteSpace(user.Phone))
            return "Phone number cannot be empty.";

        else if (!Regex.IsMatch(user.Phone, @"^\d{10}$"))
            return $"{user.Phone} is invalid. Phone must be 10 digits.";
        
        return "Phone number is invalid.";
    }
}
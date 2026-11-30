using System.Text.RegularExpressions;

namespace TaskMaster.Application.Extensions;

public static class FormatPhoneNumber
{
    private static string _patern = @"^[^+]+$";
    
    public static string Foramt(this string phoneNumber)
    {
        string _phoneNumber = "";
        
        string[] phoneNumberParts = phoneNumber.Split(' ');

        foreach (string number in phoneNumberParts)
        {
            bool isEmpty = string.IsNullOrWhiteSpace(number);
            
            if (isEmpty || Regex.IsMatch(number, _patern)) continue;

            _phoneNumber += number;
        }
        
        return _phoneNumber;
    }
}
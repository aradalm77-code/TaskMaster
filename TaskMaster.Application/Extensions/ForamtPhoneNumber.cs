using System.Text.RegularExpressions;

namespace TaskMaster.Application.Extensions;

public static class FormatPhoneNumber
{
    private static readonly string _patern = @"^[^0-9]+$";

    public static string ForamtPhoneNumber(this string phoneNumber)
    {
        var _phoneNumber = "";
        phoneNumber.Replace(" ", "");
        foreach (var number in phoneNumber)
        {

            if (Regex.IsMatch(number.ToString(), _patern)) continue;

            _phoneNumber += number;
        }

        return _phoneNumber;
    }
}
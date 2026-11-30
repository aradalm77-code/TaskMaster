using System.Text.RegularExpressions;

namespace TaskMaster.Application.Extensions;

public static class FormatPhoneNumber
{
    private static readonly string _patern = @"^[^+]+$";

    public static string ForamtPhoneNumber(this string phoneNumber)
    {
        var _phoneNumber = "";

        var phoneNumberParts = phoneNumber.Split(' ');

        foreach (var number in phoneNumberParts)
        {
            var isEmpty = string.IsNullOrWhiteSpace(number);

            if (isEmpty || Regex.IsMatch(number, _patern)) continue;

            _phoneNumber += number;
        }

        return _phoneNumber;
    }
}
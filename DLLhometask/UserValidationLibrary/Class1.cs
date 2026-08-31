using System.Text.RegularExpressions;

namespace UserValidationLibrary
{
    public static class UserValidator
    {
 
        public static bool ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return false;

            return Regex.IsMatch(
                fullName,
                @"^[\p{L}\s]+$"
            );
        }


        public static bool ValidateAge(string age)
        {
            if (string.IsNullOrWhiteSpace(age))
                return false;

            return Regex.IsMatch(
                age,
                @"^\d+$"
            );
        }


        public static bool ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return Regex.IsMatch(
                phone,
                @"^\+380\d{9}$"
            );
        }

        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"
            );
        }
    }
}
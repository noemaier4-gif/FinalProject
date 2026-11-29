using System.Text.RegularExpressions;

namespace Services
{
    public static class Validator
    {
        public static bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username, "^[a-zA-Z0-9_]{3,20}$");
        }

        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPassword(string password)
        {
            if (password.Length < 6)
                return false;

            bool hasLetter = false;
            bool hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c))
                    hasLetter = true;
                if (char.IsDigit(c))
                    hasDigit = true;
            }
            return hasLetter && hasDigit;
        }

        public static string PasswordRules => "סיסמה: לפחות 6 תווים, עם אות אחת וספרה אחת לפחות";
    }
}

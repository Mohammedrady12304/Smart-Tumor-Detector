using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TumorDetecto.Core.Utilities.Validators
{
    public static class UserInputValidator
    {
        public static bool IsValidEmail(string input)
        {
            return Regex.IsMatch(input,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }

        public static bool IsValidPhone(string input)
        {
            return Regex.IsMatch(input,
                @"^\+?[0-9]{1,4}?([0-9]{6,14})$");
        }
    }
}

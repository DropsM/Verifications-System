using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace EmployeeVerification.Models
{
    public class Validation:ValidationAttribute
    {
        public static bool IsIdValid(string number)
        {

            if (number == null) return true; // Handle [Required] separately
            string IdNumber = number.ToString().Trim();

            // Must be 13 digits
            if (IdNumber.Length != 13 || !long.TryParse(IdNumber, out _))
                return false;

            // Check date validity
            string dobPart = IdNumber.Substring(0, 6);
            if (!DateTime.TryParseExact(dobPart, "yyMMdd", null, System.Globalization.DateTimeStyles.None, out _))
                return false;

            // Validate checksum (Luhn)
            return IsLuhnValid(IdNumber);
        }

        public static bool IsLuhnValid(string id)
        {
            int sum = 0;
            bool alternate = false;

            for (int i = id.Length - 1; i >= 0; i--)
            {
                int n = int.Parse(id[i].ToString());

                if (alternate)
                {
                    n *= 2;
                    if (n > 9)
                        n -= 9;
                }

                sum += n;
                alternate = !alternate;
            }

            return (sum % 10 == 0);
        }
        public static bool IsSarsValid(string sarsNumber)
        {
            if (string.IsNullOrEmpty(sarsNumber) || !Regex.IsMatch(sarsNumber, @"^\d{10}$"))
            {
                return false;
            }

            //Check
            char First = sarsNumber[0];
            return "01239".Contains(First);

            ////Must be 10 digits, numeric, not starting with zero
            //return sarsNumber.Length == 10 && long.TryParse(sarsNumber, out _) && !sarsNumber.StartsWith("0");
        }
        public static bool IsUifValid(string number)
        {
            //if (number == null) return true;
            if (string.IsNullOrWhiteSpace(number))
                return false;

            string uifNumber = number.ToString().Trim().ToUpper();

            // Remove possible 'U' prefix and slashes
            uifNumber = Regex.Replace(uifNumber, @"[^\d]", "");

            // Must be exactly 8 digits
            return uifNumber.Length == 8 && long.TryParse(uifNumber, out _);
        }
    }
}


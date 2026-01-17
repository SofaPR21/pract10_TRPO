using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace практическая__7.Validation
{
    public class PhoneNumberValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Поле номера телефона обязательно для заполнения");
            }

            string cleanInput = input;

            if (input.StartsWith("+"))
            {
                cleanInput = "+" + Regex.Replace(input.Substring(1), @"[^\d]", "");
            }
            else
            {
                cleanInput = Regex.Replace(input, @"[^\d]", "");
            }

            if (cleanInput.Replace("+", "").Length < 10)
            {
                return new ValidationResult(false, "Номер телефона слишком короткий");
            }

            if (cleanInput.StartsWith("+7") && cleanInput.Length == 12)
            {
                return ValidationResult.ValidResult;
            }
            else if (cleanInput.StartsWith("8") && cleanInput.Length == 11)
            {
                return ValidationResult.ValidResult;
            }
            else if (cleanInput.StartsWith("7") && cleanInput.Length == 11)
            {
                return ValidationResult.ValidResult;
            }
            else if (cleanInput.Length == 10 && !cleanInput.StartsWith("+"))
            {
                return ValidationResult.ValidResult;
            }
            else
            {
                return new ValidationResult(false, "Неверный формат номера.");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace практическая__7.Validation
{
    class DateValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Поле даты обязательно для заполнения");
            }

            if (!DateTime.TryParse(input, cultureInfo, DateTimeStyles.None, out DateTime dateValue))
            {
                //return new ValidationResult(false, "Неверный формат даты");
            }

            if (dateValue > DateTime.Now)
            {
                return new ValidationResult(false, "Дата не может быть в будущем");
            }

            return ValidationResult.ValidResult;
        }
    }
}

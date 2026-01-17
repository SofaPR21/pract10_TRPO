using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace практическая__7.Converters
{
    public class DateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return string.Empty;

            if (value is DateTime date)
                return date.ToString("d", culture);

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return DateTime.MinValue;

            string strValue = value.ToString();

            if (string.IsNullOrEmpty(strValue))
                return DateTime.MinValue;

            if (DateTime.TryParse(strValue, culture, DateTimeStyles.None, out DateTime result))
                return result;

            return DateTime.MinValue;
        }
    }
}

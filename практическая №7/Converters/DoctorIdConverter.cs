using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace практическая__7.Converters
{
    public class DoctorIdConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return string.Empty;

            if (value is int id)
                return id.ToString();

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return 0;

            string strValue = value.ToString();

            if (string.IsNullOrEmpty(strValue))
                return 0;

            if (int.TryParse(strValue, NumberStyles.Integer, culture, out int result))
                return result;

            return 0;
        }
    }
}

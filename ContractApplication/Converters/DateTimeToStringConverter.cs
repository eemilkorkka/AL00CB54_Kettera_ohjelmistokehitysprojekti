using System;
using System.Globalization;
using System.Windows.Data;

namespace ContractApplication.Converters
{
    public class DateTimeToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                // Check if the date is null/default (01.01.0001)
                if (dateTime == default(DateTime) || dateTime.Year == 1)
                {
                    return string.Empty;
                }

                return dateTime.ToString("dd.MM.yyyy", culture);
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

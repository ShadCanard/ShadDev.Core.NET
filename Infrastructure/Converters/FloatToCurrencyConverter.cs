using System;
using System.Globalization;
using System.Windows.Data;

namespace ShadDev.Core.NET.Infrastructure.Converters
{
    public class FloatToCurrencyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            return ((float)value).ToString("C", culture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}

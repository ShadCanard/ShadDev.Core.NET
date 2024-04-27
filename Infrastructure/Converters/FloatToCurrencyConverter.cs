using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

using Windows.Globalization.NumberFormatting;

namespace ShadDev.Core.NET.Infrastructure.Converters
{
    public class FloatToCurrencyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            CurrencyFormatter formatter = new CurrencyFormatter("EUR");
            return formatter.Format((float)value).ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}

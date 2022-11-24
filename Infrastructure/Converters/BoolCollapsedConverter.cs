using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace ShadDev.Core.NET.Infrastructure.Converters
{
    public class BooleanVisibilityConverter : BooleanConverter<Visibility>
    {
        public BooleanVisibilityConverter() : base(Visibility.Visible,Visibility.Collapsed) { }
    }
}

using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;


namespace ShadDev.Core.NET.UserControls
{
    /// <summary>
    /// ComboBox that displays the Description attribute of its items when available.
    /// Supports enum values (DescriptionAttribute on fields), objects with a "Description" property
    /// or DescriptionAttribute applied to the item/type.
    /// </summary>
    public class DescriptionComboBox : ComboBox
    {
        public DescriptionComboBox()
        {
            // Create an ItemTemplate that uses the DescriptionConverter to display a friendly text
            var template = new DataTemplate();
            var factory = new FrameworkElementFactory(typeof(TextBlock));
            var binding = new Binding
            {
                Path = new PropertyPath("."),
                Converter = new DescriptionConverter()
            };
            factory.SetBinding(TextBlock.TextProperty, binding);
            template.VisualTree = factory;
            this.ItemTemplate = template;
            // Apply MahApps ComboBox style if available in resources
            try
            {
                this.SetResourceReference(FrameworkElement.StyleProperty, "MahApps.Styles.ComboBox");
            }
            catch
            {
                // Ignore if resource is not available
            }
        }
        protected override void PrepareContainerForItemOverride(System.Windows.DependencyObject element, object item)
        {
            base.PrepareContainerForItemOverride(element, item);

            if (element is ComboBoxItem comboBoxItem)
            {
                // If the item itself is already a ComboBoxItem, leave its content as-is.
                if (item is ComboBoxItem)
                    return;

                comboBoxItem.Content = GetDisplayText(item);
            }
        }

        private class DescriptionConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                return GetDisplayText(value);
            }

            public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                return Binding.DoNothing;
            }
        }

        private static string GetDisplayText(object item)
        {
            if (item == null)
                return string.Empty;

            if (item is string s)
                return s;

            // First try TypeDescriptor attributes (covers DescriptionAttribute on the object/type)
            var attributes = TypeDescriptor.GetAttributes(item);
            if (attributes[typeof(DescriptionAttribute)] is DescriptionAttribute descAttr && !string.IsNullOrWhiteSpace(descAttr.Description))
            {
                return descAttr.Description;
            }

            var type = item.GetType();

            // If enum value, try to get DescriptionAttribute from the field
            if (type.IsEnum)
            {
                var fi = type.GetField(item.ToString());
                if (fi != null)
                {
                    var da = fi.GetCustomAttribute<DescriptionAttribute>();
                    if (da != null && !string.IsNullOrWhiteSpace(da.Description))
                        return da.Description;
                }
            }

            // If the item has a Description property, use it
            var prop = type.GetProperty("Description", BindingFlags.Public | BindingFlags.Instance);
            if (prop != null && prop.PropertyType == typeof(string))
            {
                try
                {
                    var val = prop.GetValue(item) as string;
                    if (!string.IsNullOrWhiteSpace(val))
                        return val;
                }
                catch
                {
                    // ignore errors retrieving the property
                }
            }

            // Fallback to ToString()
            return item.ToString() ?? string.Empty;
        }
    }
}

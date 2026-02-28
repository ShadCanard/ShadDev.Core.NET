using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace ShadDev.Core.NET.Infrastructure.Attributes
{
    /// <summary>
    /// Sets a setting in AppSettings.
    /// </summary>
    [System.AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
    public sealed class SettingsAttribute : Attribute
    {
        /// <summary>
        /// Registers a parameter to generate a control
        /// </summary>
        /// <param name="controlType">Type of control to generate</param>
        /// <param name="category">Category to sort the control</param>
        /// <param name="ControlName">Overrides a Control name. Will use Property Name if not set.</param>
        /// <param name="sourceHelperGetter"><see cref="DescriptionAttribute"/> of a SourceHelper (links a loaded list as a source).</param>
        public SettingsAttribute(Type controlType, string category = "General", string ControlName = null, string sourceHelperGetter = null, bool IsReadOnly = false, bool IsEnabled = true, double MaxWidth = default)
        {
            Control = (UIElement)Activator.CreateInstance(controlType);
            this.Category = category;
            if (ControlName != null) Control.GetType().GetProperty("Name").SetValue(Control, ControlName);
            ((Control)Control).Margin = new Thickness(5);
            ((Control)Control).IsEnabled = IsEnabled;
            if (controlType.GetProperties().FirstOrDefault(prop => prop.Name == "IsReadOnly") != null)
            {
                controlType.GetProperties().FirstOrDefault(prop => prop.Name == "IsReadOnly").SetValue(Control, IsReadOnly);
            }
            if (Control is ComboBox cbx)
            {
                SourceHelperBase sourceHelper = ShadDev.Core.NET.Infrastructure.BaseInstance.GetInstance().GetSourceHelper();
                Type sourceHelperType = sourceHelper.GetType();
                PropertyInfo[] pis = sourceHelperType.GetProperties();
                pis = pis.Concat(sourceHelperType.BaseType.GetProperties()).ToArray();
                PropertyInfo pi = pis.FirstOrDefault(p => p.GetCustomAttribute<DescriptionAttribute>()?.Description == sourceHelperGetter);
                object content = pi.GetValue(sourceHelper);
                cbx.ItemsSource = content as IEnumerable;
                cbx.Width = 200;
            }
            if(MaxWidth != default)
            {
                ((Control)Control).MaxWidth = MaxWidth;
            }
        }

        /// <summary>
        /// Generated Control
        /// </summary>
        public UIElement Control { get; }

        /// <summary>
        /// Category to register the Control. "General" by default.
        /// </summary>
        public string Category { get; }

    }
}

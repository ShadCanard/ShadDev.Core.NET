using System.Windows;

namespace ShadDev.Core.NET.Infrastructure
{
    /// <summary>
    /// Stores a setting value to initialize <see cref="Flyouts.SettingsFragment"/>
    /// </summary>
    public class CategorySettings
    {
        /// <summary>
        /// UserControl to load for the setting
        /// </summary>
        public UIElement userControl { get; set; }

        /// <summary>
        /// Label of the setting to load
        /// </summary>
        public string controlDescription { get; set; }

        /// <summary>
        /// Default or loaded value of the setting
        /// </summary>
        public object controlValue { get; set; }
    }
}

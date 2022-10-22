using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

using ControlzEx.Theming;

using ShadDev.Core.NET.Infrastructure.Attributes;

namespace System
{
    /// <summary>
    /// SourceHelper Base class. Contains object for list to load with <see cref="SettingsAttribute"/> as a source.
    /// </summary>
    public class SourceHelperBase
    {
        /// <summary>
        /// List of colors from Theme
        /// </summary>
        [Description("themeColorList")]
        public static List<string> ThemeColorList => ThemeManager.Current.ColorSchemes.OrderBy(t => t).ToList();
        /// <summary>
        /// List of colors from Theme
        /// </summary>
        [Description("logLevel")]
        public static List<string> LogLevel => NLog.LogLevel.AllLevels.Select(l => l.Name).ToList();
    }
}

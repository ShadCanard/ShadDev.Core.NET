using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;
using MahApps.Metro.Controls;
using Newtonsoft.Json;
using NLog;
using JsonIgnoreAttribute = Newtonsoft.Json.JsonIgnoreAttribute;
using ShadDev.Core.NET.Infrastructure.Attributes;

namespace ShadDev.Core.NET.Infrastructure
{
    /// <summary>
    /// Application's default settings. Only contains App Theme's value, Start Minimized and a method to open logs.
    /// Will generate a <see cref="Flyouts.SettingsFragment"/> fragment to load in app according to attributes
    /// </summary>
    [Serializable]
    [FilePath(@"{DATA}\settings.bin")]
    public class AppSettings
    {
        #region Default Settings List


        /// <summary>
        /// App's current Accent color
        /// </summary>
        [JsonProperty("appColor")]
        [Settings(typeof(ComboBox), sourceHelperGetter: "themeColorList")]
        [Description("{RESOURCES}AppColor")]
        public string AppColor { get; set; } = "Violet";

        /// <summary>
        /// Is the app in DarkMode ?
        /// </summary>
        [JsonProperty("darkMode")]
        [Settings(typeof(ToggleSwitch))]
        [Description("{RESOURCES}DarkMode")]
        public bool DarkMode { get; set; } = true;

        /// <summary>
        /// Is the app starting minimized ?
        /// </summary>
        [JsonProperty("startAsMinimized")]
        [Settings(typeof(ToggleSwitch))]
        [Description("{RESOURCES}StartAsMinimized")]
        public bool StartAsMinimized { get; set; }

        /// <summary>
        /// Is the app starting minimized ?
        /// </summary>
        [JsonProperty("debugMode")]
        [Settings(typeof(ToggleSwitch))]
        [Description("{RESOURCES}DebugMode")]
        public bool DebugMode { get; set; }

        /// <summary>
        /// Opens Logs folder
        /// </summary>
        [JsonIgnore]
        [XmlIgnore]
        [Settings(typeof(Button), "Logs")]
        [Description("{RESOURCES}OpenLogs")]
        public RoutedEventHandler OpenLogs => new RoutedEventHandler((s, e) => { if (!Directory.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs"))) Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs")); Process.Start(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs")); });

        [JsonProperty("logLevel")]
        [Settings(typeof(ComboBox), category: "Logs", sourceHelperGetter: "logLevel")]
        [Description("{RESOURCES}LogLevel")]
        public string MinLogLevelString { get; set; } = LogLevel.Trace.Name;

        [JsonIgnore]
        public LogLevel MinimumLogLevel { get { return LogLevel.FromString(MinLogLevelString ?? "Trace"); } set { MinLogLevelString = value.Name; } }

        [JsonProperty("useSettingsWindowCommand")]
        public bool UseSettingsWindowCommand { get; set; } = true;
        #endregion

        /// <summary>
        /// Saves the Settings
        /// </summary>
        public void Save()
        {
            SerializerHelper.Save(this);
        }


    }
}

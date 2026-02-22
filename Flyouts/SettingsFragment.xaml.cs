using MahApps.Metro.Controls;

using NLog;

using ShadDev.Core.NET.Infrastructure;
using ShadDev.Core.NET.Infrastructure.Attributes;
using ShadDev.Core.NET.UserControls;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ShadDev.Core.NET.Flyouts
{
    /// <summary>
    /// Logique d'interaction pour MainSettingsFragment.xaml
    /// </summary>
    [Description("Paramètres")]
    public partial class SettingsFragment : UserControl
    {
        /// <summary>
        /// Application Settings
        /// </summary>
        private AppSettings _settings;


        /// <summary>
        /// Events that occurs when a setting is updated
        /// </summary>
        public event EventHandler<AppSettings> SettingsUpdatedEvent;

        public SettingsFragment()
        {
            InitializeComponent();
            _settings = Instance.GetInstance().GetSettings();
            LoadLogicalElements();
        }

        /// <summary>
        /// Will load every logical element in registered <see cref="AppSettings"/>
        /// </summary>
        public void LoadLogicalElements()
        {
            PropertyInfo[] properties = _settings.GetType().GetProperties().Where(prop => prop.CanRead).ToArray();
            Dictionary<string, List<CategorySettings>> controlDictionnary = new Dictionary<string, List<CategorySettings>>();

            #region Categories et Contrôles
            foreach (PropertyInfo propertyInfo in properties)
            {
                //Getting SettingsAttribute
                SettingsAttribute attribute = propertyInfo.GetCustomAttributes<SettingsAttribute>().FirstOrDefault();

                //If the control has a SettingsAttribute
                if (attribute != null)
                {
                    //Values extractions in order to create a CategorySettings
                    CategorySettings settings = new CategorySettings()
                    {
                        userControl = attribute.Control,
                        controlValue = propertyInfo.GetValue(_settings),
                    };

                    if (propertyInfo.GetCustomAttributes<LocalizedDescriptionAttribute>().Any())
                    {
                        settings.controlDescription = propertyInfo.GetCustomAttribute<LocalizedDescriptionAttribute>()?.Description;
                    }
                    else
                    {
                        string desc = propertyInfo.GetCustomAttribute<DescriptionAttribute>()?.Description;
                        if (!string.IsNullOrWhiteSpace(desc))
                        {
                            if (desc.Contains("{RESOURCES}"))
                            {
                                var propName = desc.Replace("{Resources}", "").Replace("{resources}", "").Replace("{RESOURCES}", "");
                                string CoreValue = (string)Assembly.GetExecutingAssembly().GetTypes().SingleOrDefault(t => t.FullName.Contains("Properties.Resources"))?.GetProperty(propName)?.GetValue(Assembly.GetExecutingAssembly());
                                string AppValue = (string)Assembly.GetEntryAssembly().GetTypes().SingleOrDefault(t => t.FullName.Contains("Properties.Resources"))?.GetProperty(propName)?.GetValue(Assembly.GetEntryAssembly());
                                settings.controlDescription = AppValue ?? CoreValue;
                            }
                            else
                            {
                                settings.controlDescription = desc;
                            }
                        }
                        else
                        {
                            settings.controlDescription = "";
                        }
                    }

                    //Getting Control Name from Property (Used to get value later)
                    PropertyInfo controlNameProperty = settings.userControl.GetType().GetProperty("Name");
                    if (string.IsNullOrWhiteSpace((string)controlNameProperty.GetValue(settings.userControl))) controlNameProperty.SetValue(settings.userControl, propertyInfo.Name);

                    if (controlDictionnary.ContainsKey(attribute.Category))
                    {
                        controlDictionnary[attribute.Category].Add(settings);
                    }
                    else
                    {
                        controlDictionnary.Add(attribute.Category, new List<CategorySettings>() { settings });
                    }

                    settings.InitValue();
                }
            }
            #endregion

            LoadVisualElements(controlDictionnary);

            LoadEventElements();
        }

        /// <summary>
        /// Will load events for editing
        /// </summary>
        private void LoadEventElements()
        {
            //Subscribe the main editing event to Save and Reload the parameters
            ((DependencyObject)Content).FindLogicalChildren<CheckBox>().ToList().ForEach(cbx => cbx.Click += SaveAndReloadParameters);
            ((DependencyObject)Content).FindLogicalChildren<ComboBox>().ToList().ForEach(chk => chk.SelectionChanged += SaveAndReloadParameters);
            ((DependencyObject)Content).FindLogicalChildren<ToggleSwitch>().ToList().ForEach(toggle => toggle.Toggled += SaveAndReloadParameters);
            ((DependencyObject)Content).FindLogicalChildren<TextBox>().ToList().ForEach(chk => chk.TextChanged += SaveAndReloadParameters);
            ((DependencyObject)Content).FindLogicalChildren<PasswordBox>().ToList().ForEach(pbx => pbx.PasswordChanged += SaveAndReloadParameters);
            ((DependencyObject)Content).FindLogicalChildren<SearchBox>().ToList().ForEach(sbx => sbx.OnSearched += SaveAndReloadParameters);
            ((DependencyObject)Content).FindLogicalChildren<BrowseFolder>().ToList().ForEach(browse => browse.FolderUpdated += SaveAndReloadParameters);
        }


        /// <summary>
        /// Will save and reload the parameters
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveAndReloadParameters(object sender, RoutedEventArgs e)
        {
            //Saves the sender parameters
            if (sender is ComboBox cbx)
                _settings.GetType().GetProperties().SingleOrDefault(p => p.Name == cbx.Name).SetValue(_settings, cbx.SelectedItem);
            else if (sender is CheckBox ckx)
                _settings.GetType().GetProperties().SingleOrDefault(p => p.Name == ckx.Name).SetValue(_settings, ckx.IsChecked);
            else if (sender is ToggleSwitch toggle)
                _settings.GetType().GetProperties().SingleOrDefault(p => p.Name == toggle.Name).SetValue(_settings, toggle.IsOn);
            else if (sender is TextBox txt)
                _settings.GetType().GetProperties().SingleOrDefault(p => p.Name == txt.Name).SetValue(_settings, txt.Text);
            else if (sender is SearchBox sbx)
                _settings.GetType().GetProperties().SingleOrDefault(p => p.Name == sbx.Name).SetValue(_settings, sbx.FileName);
            else if (sender is PasswordBox pbx)
                _settings.GetType().GetProperties().SingleOrDefault(p => p.Name == pbx.Name).SetValue(_settings, pbx.Password);
            else if (sender is BrowseFolder browse)
                _settings.GetType().GetProperties().SingleOrDefault(p => p.Name == browse.Name).SetValue(_settings, browse.SelectedFolderPath);
            _settings.Save();
            //Triggers the SettingsUpdatedEvent to tell everyone there is a change
            SettingsUpdatedEvent?.Invoke(this, _settings);
            Instance.GetInstance().RefreshTheme();
        }

        /// <summary>
        /// Will load the grid with generated controls
        /// </summary>
        /// <param name="controlDictionnary"></param>
        public void LoadVisualElements(Dictionary<string, List<CategorySettings>> controlDictionnary)
        {
            try
            {
                //Getting rows
                int NumberOfRows = (controlDictionnary.Keys.Count * 2) + controlDictionnary.Values.Select(v => v.Count).Sum();

                // Initializing new Grid.
                Grid settingsGrid = new Grid();
                settingsGrid.Margin = new Thickness(10);
                settingsGrid.Children.Clear();
                Content = settingsGrid;

                // Adding Rows and Colums to Grid.
                RowDefinition[] rows = new RowDefinition[NumberOfRows + 1];
                ColumnDefinition[] columns = new ColumnDefinition[2];

                // Draw Rows.
                for (int i = 0; i < NumberOfRows + 1; i++)
                {
                    rows[i] = new RowDefinition();
                    settingsGrid.RowDefinitions.Add(rows[i]);

                    // Setting Row height.
                    rows[i].Height = GridLength.Auto;
                }
                // Draw Columns.
                for (int i = 0; i < 2; i++)
                {
                    columns[i] = new ColumnDefinition();
                    settingsGrid.ColumnDefinitions.Add(columns[i]);
                    columns[i].Width = GridLength.Auto;
                }
                int currentRow = -1;

                //For each registered category
                foreach (string Key in controlDictionnary.Keys)
                {
                    //Creates the Category Header
                    TextBlock category = new TextBlock();
                    category.FontWeight = FontWeights.Bold;
                    category.Text = Key;
                    Grid.SetRow(category, ++currentRow);
                    Grid.SetColumn(category, 0);
                    Grid.SetColumnSpan(category, 2);
                    settingsGrid.Children.Add(category);

                    Separator separator = new Separator();
                    Grid.SetRow(separator, ++currentRow);
                    Grid.SetColumn(separator, 0);
                    Grid.SetColumnSpan(separator, 2);
                    settingsGrid.Children.Add(separator);

                    //For earch registered control in the Category
                    foreach (CategorySettings settings in controlDictionnary[Key])
                    {
                        //If it's not a button, add a description
                        if (!(settings.userControl is Button))
                        {
                            //Adding Description
                            TextBlock description = new TextBlock();
                            description.Margin = new Thickness(5);
                            description.VerticalAlignment = VerticalAlignment.Center;
                            description.Text = settings.controlDescription;
                            Grid.SetRow(description, ++currentRow);
                            Grid.SetColumn(description, 0);
                            settingsGrid.Children.Add(description);
                            //Adding control
                            Grid.SetRow(settings.userControl, currentRow);
                        }
                        else
                        {
                            //Adding Button
                            Grid.SetRow(settings.userControl, ++currentRow);
                        }
                        Grid.SetColumn(settings.userControl, 1);
                        settingsGrid.Children.Add(settings.userControl);
                    }
                }
            }
            catch (Exception Ex)
            {
                Instance.GetInstance().Log(LogLevel.Error, "Cannot initiate Settings Fragment", Ex);
            }
        }
    }
}

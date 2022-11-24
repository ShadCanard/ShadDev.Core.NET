using ShadDev.Core.NET.Flyouts;

using System;
using System.Collections.Generic;
using System.Linq;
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

namespace ShadDev.Core.NET.UserControls
{
    /// <summary>
    /// Logique d'interaction pour SettingsMainFragment.xaml
    /// </summary>
    public partial class SettingsMainFragment : UserControl
    {
        private string _title;
        public Dictionary<string,UserControl>? _fragmentStack;

        public SettingsMainFragment()
        {
            InitializeComponent();
            SetMainContent<SettingsFragment>("Settings");
            RefreshFragment();
        }

        public void SetMainContent<T>(string Title, params object[] args) where T : UserControl
        {
            if(_fragmentStack == null)
            {
                _fragmentStack = new Dictionary<string,UserControl>();
            }
            UserControl toAdd = Instance.GetInstance().GetFragment<T>(args);
            _fragmentStack.Add(Title ?? "frag" + _fragmentStack.Count.ToString(),toAdd);
            ucMain.Content = toAdd;
            if (!string.IsNullOrWhiteSpace(Title)) _title = Title;
            else _title ??= "Settings";
            RefreshFragment();
        }

        public void RefreshFragment()
        {
            btnPrevious.IsEnabled = _fragmentStack != null && _fragmentStack.Count > 1;
            txtTitle.Text = _title;
        }

        private void OnPreviousClick(object sender, RoutedEventArgs e)
        {
            string newTitle;
            UserControl newContent;
            if (_fragmentStack == null) return;
            var lastFragment = _fragmentStack.LastOrDefault();
            _fragmentStack.Remove(lastFragment.Key);
            KeyValuePair<string,UserControl>? toShow = _fragmentStack.LastOrDefault();
            if(toShow != null)
            {
                newContent = toShow.Value.Value;
                if (!toShow.Value.Key.StartsWith("frag"))
                {
                    newTitle = toShow.Value.Key;
                }
                else
                {
                    newTitle = String.Empty;
                }
                _title = newTitle;
                ucMain.Content = newContent;
                RefreshFragment();
            }

        }
    }
}

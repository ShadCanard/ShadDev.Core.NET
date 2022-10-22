using Microsoft.Win32;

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
    /// Logique d'interaction pour SearchBox.xaml
    /// </summary>
    public partial class SearchBox : UserControl
    {
        public string FileName
        {
            get { return txtSearch.Text; }
            set { txtSearch.Text = value; }
        }

        public event EventHandler<RoutedEventArgs> OnSearched;

        public SearchBox()
        {
            InitializeComponent();
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            var res = ofd.ShowDialog();
            if (res.Value)
            {
                FileName = ofd.FileNames.Aggregate((s, s1) => s + " " + s1).Trim();
                OnSearched?.Invoke(this, new RoutedEventArgs());
            }
        }
    }
}

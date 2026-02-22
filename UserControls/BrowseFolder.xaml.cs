using System.Windows;
using System.Windows.Forms;
using UserControl = System.Windows.Controls.UserControl;

namespace ShadDev.Core.NET.UserControls
{
    public partial class BrowseFolder : UserControl
    {
        public BrowseFolder()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Event fired when the selected folder path changes.
        /// </summary>
        public event RoutedEventHandler FolderUpdated;

        public string SelectedFolderPath
        {
            get => (string)GetValue(SelectedFolderPathProperty);
            set => SetValue(SelectedFolderPathProperty, value);
        }

        public static readonly DependencyProperty SelectedFolderPathProperty =
            DependencyProperty.Register(nameof(SelectedFolderPath), typeof(string), typeof(BrowseFolder), new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedFolderPathChanged));

        private static void OnSelectedFolderPathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (BrowseFolder)d;
            if (control.PathTextBox != null)
            {
                control.PathTextBox.Text = e.NewValue as string ?? string.Empty;
            }

            // Notify subscribers that the folder has been updated
            control.FolderUpdated?.Invoke(control, new RoutedEventArgs());
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Sélectionner un dossier";
                dlg.ShowNewFolderButton = true;
                if (!string.IsNullOrEmpty(SelectedFolderPath))
                    dlg.SelectedPath = SelectedFolderPath;
                var res = dlg.ShowDialog();
                if (res == DialogResult.OK || res == DialogResult.Yes)
                {
                    SelectedFolderPath = dlg.SelectedPath;
                }
            }
        }
    }
}

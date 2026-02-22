using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace ShadDev.Core.NET.UserControls
{
    public partial class BrowseFile : UserControl
    {
        public BrowseFile()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Event fired when the selected file path changes.
        /// </summary>
        public event RoutedEventHandler FileUpdated;

        public string SelectedFilePath
        {
            get => (string)GetValue(SelectedFilePathProperty);
            set => SetValue(SelectedFilePathProperty, value);
        }

        public static readonly DependencyProperty SelectedFilePathProperty =
            DependencyProperty.Register(nameof(SelectedFilePath), typeof(string), typeof(BrowseFile), new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedFilePathChanged));

        private static void OnSelectedFilePathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (BrowseFile)d;
            if (control.FilePathTextBox != null)
            {
                control.FilePathTextBox.Text = e.NewValue as string ?? string.Empty;
            }

            control.FileUpdated?.Invoke(control, new RoutedEventArgs());
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.CheckFileExists = true;
            dlg.CheckPathExists = true;
            if (!string.IsNullOrEmpty(SelectedFilePath))
            {
                try
                {
                    var dir = Path.GetDirectoryName(SelectedFilePath);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) dlg.InitialDirectory = dir;
                    dlg.FileName = Path.GetFileName(SelectedFilePath);
                }
                catch
                {
                    // ignore invalid path
                }
            }

            bool? result = dlg.ShowDialog();
            if (result == true)
            {
                SelectedFilePath = dlg.FileName;
            }
        }
    }
}

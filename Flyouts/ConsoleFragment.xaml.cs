using NLog;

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

namespace ShadDev.Core.NET.Flyouts
{

    /// <summary>
    /// Logique d'interaction pour ConsoleFragment.xaml
    /// </summary>
    public partial class ConsoleFragment : UserControl
    {
        public ConsoleFragment()
        {
            InitializeComponent();
        }

        public void WriteLine(object Message, Exception e, string Level)
        {
            WriteLine($"{Message} {Environment.NewLine} {e}", Level);
        }

        public void WriteLine(string Message, string Level)
        {
            LogLevel level;
            try
            {
                level = LogLevel.FromString(Level.ToUpperInvariant());
                WriteLine($"[{level}] {Message}");
            }
            catch
            {
                WriteLine("Erreur dans le niveau de log", LogLevel.Error.Name);
            }
        }

        public void WriteLine(string Message)
        {
            txtConsoleOut.Text += $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {Message} {Environment.NewLine}";
        }

        private void OnClipboardClick(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(txtConsoleOut.Text);
        }

        private void OnOpenLogFileClick(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Process.Start(Instance.GetInstance().GetCurrentLogFilePath());
        }

        private void OnOpenLogFolderClick(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Process.Start(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs"));
        }
    }
}

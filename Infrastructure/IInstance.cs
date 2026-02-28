using ControlzEx.Theming;
using NLog;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ShadDev.Core.NET.Infrastructure.Factory;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace ShadDev.Core.NET.Infrastructure
{
    public class NavigationEventArgs : EventArgs
    {
        public Type NavigationType { get; set; }

        public Uri NavigationDestination { get; set; }

        public object[] NavigationData { get; set; }
    }

    public class DarkModeEventArgs : EventArgs
    {
        public bool DarkMode { get; set; }
    }

    /// <summary>
    /// Public contract extracted from BaseInstance. Contains the methods and events
    /// used by consumers of the Instance functionality.
    /// </summary>
    public interface IInstance
    {
        event EventHandler<NavigationEventArgs> DoNavigate;

        event EventHandler<DarkModeEventArgs> OnDarkModeToggled;

        string GetCurrentLogFilePath();

        BaseInstance UseSQLite(bool useSQLite);

        Repository<T> GetRepository<T>();

        BaseInstance CreateRepository<T>();

        BaseInstance CreateRepository(params Type[] inTypes);

        BaseInstance SaveRepositories();

        T GetFactory<T>() where T : IFactory;

        TWin GetWindow<TWin, TFrag>(bool argsForWindow = false, params object[] args)
            where TWin : Window
            where TFrag : UserControl;

        T GetWindow<T>(params object[] args) where T : Window;

        Window GetWindow(Type windowType, params object[] args);

        T GetFragment<T>(params object[] args) where T : FrameworkElement;

        StackRepository GetStackRepository();

        BaseInstance RegisterFragment<T>(UserControl uc) where T : UserControl;

        Window OpenDisposableFragment<Fragment, WindowType>(params object[] args)
            where Fragment : UserControl
            where WindowType : Window;

        Window OpenDisposableFragment(Type fragmentType, Type WindowType, params object[] args);

        Window GetMainWindow();

        BaseInstance Init(Application app);

        BaseInstance ShutdownApp();

        string GetLocalizedStringFromKey(string resourceKey);

        SourceHelperBase GetSourceHelper();

        BaseInstance SetSourceHelper(SourceHelperBase sourceHelper);

        AppSettings GetSettings();

        T GetSettings<T>() where T : AppSettings;

        BaseInstance SetSettings<T>() where T : AppSettings;

        Point GetMousePositionOnApp();

        string OpenFile(string FileFilter = default);

        string OpenImage();

        BaseInstance Log(LogLevel level, object toLog, Exception e = null);

        BaseInstance Log(string Level, object ToLog, Exception Exception = null);

        Theme CurrentTheme { get; }

        BaseInstance RefreshTheme();

        BaseInstance SetTitle(string title);

        string GetTitle();

        BaseInstance ToggleDarkMode();

        BaseInstance EnableDiscordRPC(string AppID);

        BaseInstance SetDiscordPresence(string PresenceMessage, bool WithTimeStamp = false, string presenceAssetLarge = null, string presenceAssetSmall = null);

        Dispatcher GetDispatcher();

        object OpenFile<T>(string filter);

        string GetAppVersionSimple();

        string GetAppVersion();

        BaseInstance SetContent(object content);

        T GetContent<T>();

        BaseInstance ClearContent<T>();

        void PlayAudioAsync(string audioFilePath);

        BitmapImage GetImageFromSVG(string path);

        BitmapImage GetImageFromSegoeMDL2Assets(string text);
    }
}

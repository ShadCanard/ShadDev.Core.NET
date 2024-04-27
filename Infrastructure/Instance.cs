using ControlzEx.Theming;

using DiscordRPC;

using MahApps.Metro.Controls;
using MahApps.Metro.IconPacks;

using Microsoft.Toolkit.Uwp.Notifications;
using Microsoft.Win32;

using NAudio.Wave;

using NLog;

using Notifications.Wpf.Core;

using ShadDev.Core.NET;
using ShadDev.Core.NET.Flyouts;
using ShadDev.Core.NET.Infrastructure;
using ShadDev.Core.NET.Infrastructure.Attributes;
using ShadDev.Core.NET.Infrastructure.Exceptions;
using ShadDev.Core.NET.Infrastructure.Factory;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

using Windows.Foundation.Metadata;

using Button = System.Windows.Controls.Button;

namespace System
{
    /// <summary>
    /// Singleton instance of the application
    /// </summary>
    public partial class Instance
    {

        #region Properties

        private static Instance _instance;

        private DiscordRpcClient _rpcClient;
        private RichPresence _presence;

        private List<Window> _win;

        private List<UserControl> _fragments;
        private List<Page> _pages;
        private Dictionary<Type, object> _content;
        private static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        private AppSettings _settings;
        private ShadLocales _locales;
        private SourceHelperBase _sourceHelper;
        private Type _mainWindowType;
        private string _title;
        private bool _useSQLite;
        private bool _useConsoleCommand = true;
        private bool _useSettingsCommand = true;
        private NotificationManager _notificationManager;

        public event EventHandler<NavigationEventArgs> DoNavigate;

        public class NavigationEventArgs : EventArgs
        {
            public Type NavigationType { get; set; }

            public Uri NavigationDestination { get; set; }

            public object[] NavigationData { get; set; }

        }

        public event EventHandler<DarkModeEventArgs> OnDarkModeToggled;

        public class DarkModeEventArgs : EventArgs
        {
            public bool DarkMode { get; set; }
        }

        public Instance Navigate<T>(object sender, params object[] args) where T : FrameworkElement
        {
            DoNavigate?.Invoke(sender,
                new NavigationEventArgs()
                { NavigationType = typeof(T).GetNavigationType(), NavigationDestination = typeof(T).GetNavigationUri(), NavigationData = args });
            return _instance;
        }

        private List<IRepository> _repositories;
        private List<IFactory> _factories;
        private Application _app;
        private FlyoutsControl _flyctrl;

        internal string GetCurrentLogFilePath()
        {
            return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", DateTime.Now.Year.ToString(), DateTime.Now.ToString("MM - MMMM"), DateTime.Now.ToString("yyyy-MM-dd") + "_log.log");
        }

        #endregion

        #region Methods


        #region Repository Methods

        public Instance UseSQLite(bool useSQLite)
        {
            _useSQLite = useSQLite;
            return _instance;
        }

        internal bool DoUseSQLite()
        {
            return _useSQLite;
        }

        /// <summary>
        /// Returns a registered repository. Returns null if none or not initialized.
        /// </summary>
        /// <typeparam name="T">Repository Type.</typeparam>
        /// <returns></returns>
        public Repository<T> GetRepository<T>()
        {
            if (_repositories == null) return default;
            return (Repository<T>)_repositories.FirstOrDefault(r => r.GetType() == typeof(Repository<T>));
        }

        /// <summary>
        /// Creates a repository of type T. 
        /// </summary>
        /// <typeparam name="T">The type. Must implement <see cref="FilePathAttribute" /> and <see cref="SerializableAttribute"/> Attribute</typeparam>
        public Instance CreateRepository<T>()
        {
            CreateRepository(typeof(T));
            return this;
        }

        /// <summary>
        /// Creates reposotories of given types
        /// </summary>
        /// <param name="inTypes">Types to create</param>
        public Instance CreateRepository(params Type[] inTypes)
        {
            if (_repositories == null) _repositories = new List<IRepository>();
            foreach (Type type in inTypes)
            {
                if (!type.IsSerializable) throw new NotImplementedException(string.Format("Type {0} must be serializable", type.Name));
                Type repoType = typeof(Repository<>).MakeGenericType(type);
                if (_repositories.FirstOrDefault(r => r.GetType() == repoType) != null)
                {
                    Type AlreadyInitializedExceptionType = typeof(AlreadyInitializedException<>).MakeGenericType(type);
                    throw (Exception)Activator.CreateInstance(AlreadyInitializedExceptionType, "Repository is already initialized");
                }
                _repositories.Add((IRepository)Activator.CreateInstance(repoType));
            }
            return this;
        }

        public Instance SaveRepositories()
        {
            if (_repositories != null)
                _repositories.ForEach(r => r.SaveEdit());
            return _instance;
        }

        public T GetFactory<T>() where T : IFactory
        {
            //Si la liste des Factories n'est pas créée
            if (_factories == null)
            {
                //On l'initialise
                _factories = new List<IFactory>();
            }

            //Si la factory n'existe pas dans la liste
            if (!_factories.Any(f => f.GetType() == typeof(T)))
            {
                //On crée une instance de la factory et on l'insère dans la liste des factories
                _factories.Add((IFactory)Activator.CreateInstance(typeof(T)));
            }
            //On retourne la factory demandée
            return (T)_factories.FirstOrDefault(factory => factory.GetType() == typeof(T));
        }

        #endregion

        #region Windows And Fragments Methods

        /// <summary>
        /// Loads a Window from Generic, replaces its content by a Fragment with arguments from Generic
        /// </summary>
        /// <typeparam name="TWin">Window type</typeparam>
        /// <typeparam name="TFrag">Fragment type to load in Window</typeparam>
        /// <param name="args">Fragment Args</param>
        /// <returns></returns>
        public TWin GetWindow<TWin, TFrag>(bool argsForWindow = false, params object[] args) where TWin : Window where TFrag : UserControl
        {
            TWin win = null;
            if (argsForWindow)
            {
                win = GetWindow<TWin>(args);
                win.Content = GetFragment<TFrag>();
            }
            else
            {
                win = GetWindow<TWin>();
                win.Content = GetFragment<TFrag>(args);
            }
            if (typeof(TFrag).ContainsAttribute<DescriptionAttribute>())
            {
                win.Title = typeof(TFrag).GetCustomAttribute<DescriptionAttribute>()?.Description;
            }

            if (typeof(TFrag).ContainsAttribute<DisposableWindowAttribute>())
            {
                DisposableWindowAttribute attr = typeof(TFrag).GetCustomAttribute<DisposableWindowAttribute>();
                win.Width = attr.Width;
                win.Height = attr.Height;
            }
            else
            {
                win.Width = (double)typeof(TWin).GetProperty("Width").GetValue(Activator.CreateInstance<TWin>());
                win.Height = (double)typeof(TWin).GetProperty("Height").GetValue(Activator.CreateInstance<TWin>());
            }

            return win;
        }

        /// <summary>
        /// Returns a window from Generic. Creates it if not already initialized in.
        /// </summary>
        /// <typeparam name="T">Window Type. Must inherit <see cref="Window"/></typeparam>
        /// <param name="args">Window Arguments. Will always regenerate window if not null</param>
        /// <returns></returns>
        public T GetWindow<T>(params object[] args) where T : Window
        {
            return GetWindow(typeof(T), args) as T;
        }

        /// <summary>
        /// Returns a window from Type. Creates it if not already initialized in.
        /// </summary>
        /// <param name="windowType">Window Type. Must inherit <see cref="Window"/></typeparam>
        /// <param name="args">Window Arguments. Will always regenerate window if not null</param>
        /// <returns></returns>
        public Window GetWindow(Type windowType, params object[] args)
        {
            //Vérification qu'il s'agit d'un type dérivant de Window ou MetroWindow
            if (windowType.BaseType != typeof(MetroWindow) && windowType.BaseType != typeof(Window)) throw new ArgumentException("Wanted Type must derivate from Window or MetroWindow !");

            //Adding to Windows list
            if (_win == null) _win = new List<Window>();
            if (args?.Length > 0 && _win.SingleOrDefault(t => t.GetType() == windowType) != null)
            {
                Window toDelete = _win.Single(t => t.GetType() == windowType);
                _win.Remove(toDelete);
            }
            if (_win.SingleOrDefault(t => t.GetType() == windowType) == null) _win.Add(Activator.CreateInstance(windowType, args) as Window);

            //Ajout de l'évènement de masquage au lieu de la fermeture
            Window _toReturn = _win.Single(t => t.GetType() == windowType);
            if (_toReturn.GetType().GetCustomAttributes<DisposeWindowAttribute>().Any())
            {
                _toReturn.Closing += new CancelEventHandler((s, t) =>
                {
                    if (_win != null && _win.Count > 0)
                        _win.Remove(_toReturn);
                });
            }
            else
            {
                _toReturn.Closing += new CancelEventHandler((s, t) =>
                {
                    t.Cancel = true;
                    try { _toReturn.Hide(); }
                    catch
                    {
                        //Show must go on
                    }
                });
            }
            return _toReturn;
        }

        /// <summary>
        /// Returns a fragment from Generic. Creates it if not already initialized in.
        /// </summary>
        /// <typeparam name="T">Fragment Type. Must inherit <see cref="UserControl"/></typeparam>
        /// <param name="args">Fragment Arguments. Will always regenerate fragment if not null</param>
        /// <returns></returns>
        public T GetFragment<T>(params object[] args) where T : FrameworkElement
        {
            if (typeof(T).Is(typeof(UserControl)))
                return GetUserControl(typeof(T), args) as T;
            else if (typeof(T).Is(typeof(Page)))
            {
                return GetPage(typeof(T), args) as T;
            }
            else
                throw new NotImplementedException("Object must be a Page or a UserControl");
        }

        public Instance RegisterFragment<T>(UserControl uc) where T : UserControl
        {
            if (_fragments == null) _fragments = new List<UserControl>();
            if (_fragments.OfType<T>().Any())
            {
                _fragments.Remove(_fragments.OfType<T>().First());
            }
            _fragments.Add(uc);
            return _instance;
        }

        private Page GetPage(Type fragmentType, params object[] args)
        {
            if (_pages == null) _pages = new List<Page>();
            if (args?.Length > 0 && _pages.SingleOrDefault(t => t.GetType() == fragmentType) != null)
            {
                Page toDelete = _pages.Single(t => t.GetType() == fragmentType);
                _pages.Remove(toDelete);
            }
            if (_pages.SingleOrDefault(t => t.GetType() == fragmentType) == null) _pages.Add(Activator.CreateInstance(fragmentType, args) as Page);
            return _pages.Single(t => t.GetType() == fragmentType);
        }

        /// <summary>
        /// Returns a fragment from Type. Creates if not already intialized in
        /// </summary>
        /// <param name="Type">Fragment Type. Must inherit <see cref="UserControl"/></typeparam>
        /// <param name="args">Fragment Arguments. Will always regenerate fragment if not null</param>
        /// <returns></returns>
        public UserControl GetUserControl(Type fragmentType, params object[] args)
        {
            if (_fragments == null) _fragments = new List<UserControl>();
            if (args?.Length > 0 && _fragments.SingleOrDefault(t => t.GetType() == fragmentType) != null)
            {
                UserControl toDelete = _fragments.Single(t => t.GetType() == fragmentType);
                _fragments.Remove(toDelete);
            }
            if (_fragments.SingleOrDefault(t => t.GetType() == fragmentType) == null) _fragments.Add(Activator.CreateInstance(fragmentType, args) as UserControl);
            return _fragments.Single(t => t.GetType() == fragmentType);
        }

        /// <summary>
        /// Sets Main Window. 
        /// </summary>
        /// <param name="window">App's Main Window</param>
        public Instance SetMainWindow(Window window)
        {
            if (_win == null) _win = new List<Window>();
            if (_mainWindowType != null || _win.SingleOrDefault(w => w.GetType() == window.GetType()) != null) throw new AlreadyInitializedException("MainWindow already initialized !");
            _mainWindowType = window.GetType();
            _win.Add(window);

            window.Width = 1280;
            window.Height = 720;
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            window.WindowState = GetSettings<AppSettings>().StartAsMinimized ? WindowState.Minimized : WindowState.Normal;
            window.Closing += new CancelEventHandler((o, t) => { ShutdownApp(); });
            if (window is MetroWindow mWin)
            {
                if (mWin.Flyouts == null) mWin.Flyouts = new FlyoutsControl();
                Enum.GetValues(typeof(Position)).Cast<Position>().ToList().ForEach(pos => mWin.Flyouts.Items.Add(new Flyout() { Position = pos }));
                SetFlyoutControl(mWin.Flyouts);
                    InitializeRightWindowCommands();
            }
            if (window.Title == "MainWindow") window.Title = GetTitle() ?? Assembly.GetEntryAssembly().GetName().Name;

            return this;
        }

        public Instance UseConsoleCommand(bool enable = true)
        {
            _useConsoleCommand = enable;
            return this;
        }

        public Instance UseSettingsCommand(bool enable = true)
        {
            _useSettingsCommand = enable;
            return this;
        }

        private void InitializeRightWindowCommands()
        {
            if(_useConsoleCommand)
            {
            AddRightWindowCommand(PackIconMaterialKind.Console, "Console", "Console", new RoutedEventHandler((sender, e) => Instance.GetInstance().OpenFlyout<ConsoleFragment>(pos: Position.Top, Header: "Console", ClosesOtherFlyouts: true)));
            }
            if (GetSettings().UseSettingsWindowCommand && _useSettingsCommand)
                AddRightWindowCommand(PackIconMaterialKind.Cog, "Parameters", "Parameters", new RoutedEventHandler((sender, e) => Instance.GetInstance().OpenFlyout<SettingsFragment>(pos: Position.Left, Header: "Parameters", ClosesOtherFlyouts: true)));
        }

        public Instance AddRightWindowCommand(PackIconMaterialKind Icon, string Text, string Name, RoutedEventHandler eventHandler)
        {

            Button ParametersButton = new Button();

            PackIconMaterial TextIcon = new PackIconMaterial();
            TextIcon.Kind = Icon;
            TextIcon.HorizontalAlignment = HorizontalAlignment.Center;
            TextIcon.VerticalAlignment = VerticalAlignment.Center;

            TextBlock txtText = new TextBlock();
            txtText.Text = Text;
            txtText.Margin = new Thickness(4, 0, 0, 0);
            txtText.HorizontalAlignment = HorizontalAlignment.Center;
            txtText.VerticalAlignment = VerticalAlignment.Center;

            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.Children.Add(TextIcon);
            sp.Children.Add(txtText);

            ParametersButton.Name = Name;
            ParametersButton.Content = sp;
            ParametersButton.Click += eventHandler;

            MetroWindow mWin = (MetroWindow)GetWindow(_mainWindowType);
            WindowCommands cmd = new WindowCommands();
            if (mWin.RightWindowCommands != null) cmd = mWin.RightWindowCommands;
            cmd.Items.Add(ParametersButton);
            mWin.RightWindowCommands = cmd;
            return _instance;
        }

        public Instance AddRightWindowCommand(string icon, string Text, string Name, RoutedEventHandler eventHandler)
        {
            if (Enum.GetNames(typeof(PackIconMaterialKind)).Contains(icon))
            {
                AddRightWindowCommand((PackIconMaterialKind)Enum.Parse(typeof(PackIconMaterialKind), icon), Text, Name, eventHandler);
                return _instance;
            }

            Button ParametersButton = new Button();

            TextBlock TextIcon = new TextBlock();
            TextIcon.FontFamily = new FontFamily("Segoe MDL2 Assets");
            TextIcon.Text = icon;
            TextIcon.HorizontalAlignment = HorizontalAlignment.Center;
            TextIcon.VerticalAlignment = VerticalAlignment.Center;
            TextBlock txtText = new TextBlock();
            txtText.Text = Text;
            txtText.Margin = new Thickness(4, 0, 0, 0);
            txtText.HorizontalAlignment = HorizontalAlignment.Center;
            txtText.VerticalAlignment = VerticalAlignment.Center;

            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.Children.Add(TextIcon);
            sp.Children.Add(txtText);

            ParametersButton.Content = sp;
            ParametersButton.Click += eventHandler;

            MetroWindow mWin = (MetroWindow)GetWindow(_mainWindowType);
            WindowCommands cmd = new WindowCommands();
            if (mWin.RightWindowCommands != null) cmd = mWin.RightWindowCommands;
            cmd.Items.Add(ParametersButton);
            mWin.RightWindowCommands = cmd;

            return _instance;
        }

        public Window OpenDisposableFragment<Fragment, WindowType>(params object[] args) where Fragment : UserControl where WindowType : Window
        {
            return OpenDisposableFragment(typeof(Fragment), typeof(WindowType), args);
        }

        public Window OpenDisposableFragment(Type fragmentType, Type WindowType, params object[] args)
        {
            Window window = (Window)Activator.CreateInstance(WindowType);
            if (fragmentType.GetCustomAttribute<DisposableWindowAttribute>() != null)
            {
                DisposableWindowAttribute attribute = fragmentType.GetCustomAttribute<DisposableWindowAttribute>();
                window.Width = attribute.Width;
                window.Height = attribute.Height;
                window.Title = attribute.Title;
                window.WindowStartupLocation = attribute.StartupLocation;
            }
            window.Closing += new CancelEventHandler((sender, target) => { SaveRepositories(); });
            window.Content = GetUserControl(fragmentType, args);
            return window;
        }

        public Window GetMainWindow()
        {
            return GetWindow(_mainWindowType);
        }

        public Instance UseSettingsWindowCommand(bool Use = true)
        {
            if (_settings == null) SetSettings<AppSettings>();
            GetSettings().UseSettingsWindowCommand = Use;
            GetSettings().Save();
            return this;
        }
        #endregion

        #region Apps Methods

        /// <summary>
        /// Returns current implemented and initialized <see cref="Application"/> class.
        /// </summary>
        /// <returns></returns>
        internal Application GetApp()
        {
            if (_app == null) throw new NotInitializedException<Application>("App not initialized");
            return _app;
        }

        /// <summary>
        /// Inits the Singleton Core.
        /// </summary>
        /// <param name="app">Current app. Must inherit <see cref="Application"/></param>
        public Instance Init(Application app)
        {
            _app = app;
            _locales = new ShadLocales();
            #region Logging
            var config = new NLog.Config.LoggingConfiguration();
            var logfile = new NLog.Targets.FileTarget("logfile") { FileName = @"Logs\${date:format=yyyy}\${date:format=MM}\${date:format=yyyy-MM-dd}_log.log" };
            config.AddRule(LogLevel.Trace, LogLevel.Fatal, logfile);
            NLog.LogManager.Configuration = config;

            #endregion

            if (_settings == null) _settings = new AppSettings();

            _app.DispatcherUnhandledException += new System.Windows.Threading.DispatcherUnhandledExceptionEventHandler((t, e) =>
            {
                e.Handled = e.Exception.GetType().GetCustomAttribute<FatalExceptionAttribute>() != null;
                Log(LogLevel.Fatal, e.Exception.Message, e.Exception);
            });

            RefreshTheme();

            //Adding an Exit Event in case it's not done.
            _app.Exit += new ExitEventHandler((t, e) =>
            {
                ShutdownApp();
            });

            return _instance;
        }

        /// <summary>
        /// Will unload windows and fragments to allow shutting down the application
        /// </summary>
        public Instance ShutdownApp()
        {
            _win = null;
            _fragments = null;
            if (_rpcClient != null && !_rpcClient.IsDisposed) _rpcClient.Dispose();
            _rpcClient = null;
            ToastNotificationManagerCompat.Uninstall();
            _app.Shutdown(0);

            return _instance;
        }

        /// <summary>
        /// Returns Singleton
        /// </summary>
        /// <returns></returns>
        public static Instance GetInstance()
        {
            if (_instance == null) _instance = new Instance();
            return _instance;
        }

        /// <summary>
        /// Returns a localized value from Resources
        /// </summary>
        /// <param name="resourceKey"></param>
        /// <returns></returns>
        public string GetLocalizedStringFromKey(string resourceKey)
        {
            return String.Empty; // WIP
        }


        #endregion

        #region SourceHelper Methods

        /// <summary>
        /// Returns SourceHelper registered File. Must implement <see cref="SourceHelperBase"/>.
        /// </summary>
        /// <returns></returns>
        public SourceHelperBase GetSourceHelper()
        {
            return _sourceHelper;
        }

        public Instance SetSourceHelper(SourceHelperBase sourceHelper)
        {
            _sourceHelper = sourceHelper;
            return this;
        }

        #endregion

        #region Settings Methods

        /// <summary>
        /// Tries to load settings. Will load default settings if <see cref="SetSettings{T}"/> hasn't been called yet.
        /// </summary>
        /// <returns></returns>
        public AppSettings GetSettings()
        {
            if (_settings == null) _settings = SerializerHelper.Load<AppSettings>();
#pragma warning disable S2259 // Null pointers should not be dereferenced
            if (_settings == null) _settings = (AppSettings)Activator.CreateInstance(_settings.GetType());
#pragma warning restore S2259 // Null pointers should not be dereferenced
            return _settings;
        }

        public T GetSettings<T>() where T : AppSettings
        {
            return (T)GetSettings();
        }

        /// <summary>
        /// Sets app's settings
        /// </summary>
        /// <typeparam name="T">AppSettings class. Must inherits <see cref="AppSettings"/></typeparam>
        public Instance SetSettings<T>() where T : AppSettings
        {
            if (!typeof(T).IsSerializable) throw new NotImplementedException("Settings class must be serializable");
            _settings = SerializerHelper.Load<T>();
            if (_settings == null) _settings = Activator.CreateInstance<T>();

            return this;
        }

        #endregion

        #region Flyouts and Notifications Methods

        /// <summary>
        /// Returns the <see cref="FlyoutsControl"/>. Throws an <see cref="NotInitializedException{T}"/> if not initialized first with <see cref="SetFlyoutControl(FlyoutsControl)"/> method.
        /// </summary>
        /// <returns></returns>
        public FlyoutsControl GetFlyoutControl()
        {
            if (_flyctrl == null) throw new NotInitializedException<FlyoutsControl>("FlyoutControl not initialized.");
            return _flyctrl;
        }

        /// <summary>
        /// Sets the <see cref="FlyoutsControl"/> of the current Application
        /// </summary>
        /// <param name="flyctrl"></param>
        public Instance SetFlyoutControl(FlyoutsControl flyctrl)
        {
            _flyctrl = flyctrl;
            return _instance;
        }

        /// <summary>
        /// Will load a <see cref="Flyout"/> with given Fragment type using <see cref="GetFragment{T}(object[])"/>. Opens or closes (if already opened) it afterwards.
        /// </summary>
        /// <typeparam name="T">Fragment type to load in the flyout</typeparam>
        /// <param name="pos">Flyout position</param>
        /// <param name="Header">Flyout Header</param>
        /// <param name="args">Fragment Arguments. Will always regenerate fragment if not null</param>
        public Instance OpenFlyout<T>(Position pos = Position.Left, string Header = null, bool ClosesOtherFlyouts = false, params object[] args) where T : UserControl
        {
            FlyoutsControl Flyouts = GetFlyoutControl();

            var fly = Flyouts.Items.Cast<Flyout>().First(f => f.Position == pos);

            Flyouts.Items.Cast<Flyout>().ToList().ForEach(f => f.IsOpen = false);

            if (fly.Content?.GetType() == typeof(T))
            {
                fly.IsOpen = !fly.IsOpen;
                return _instance;
            }

            fly.Header = Header ?? typeof(T).GetCustomAttributes<DescriptionAttribute>().FirstOrDefault()?.Description ?? string.Empty;
            fly.Content = Instance.GetInstance().GetFragment<T>(args);
            fly.IsOpen = true;

            return _instance;
        }


        /// <summary>
        /// Uses Windows 10 Toast Notification Manager to send Toasts to the User
        /// </summary>
        /// <param name="Title">Title of the Toast</param>
        /// <param name="Content">Content of the Toast</param>
        /// <param name="ImageURL">Image of the Toast</param>
        /// <param name="IconURL">Icon replacement of the Toast</param>
        /// <param name="AudioURL">URL of audio for the notification sound</param>
        /// <param name="RoundIcon">Icon in Round App or not</param>
        /// <param name="Buttons">List of Notification Buttons</param>
        [Deprecated("Use SendToastNotificationAsync",DeprecationType.Deprecate,1)]
        public Instance SendToastNotification(
            string? Title = default,
            string? Content = default,
            string? ImageURL = default,
            string? IconURL = default,
            string? AudioURL = default,
            bool? RoundIcon = null,
            List<NotificationButton>? Buttons = null)
        {
            ToastContentBuilder builder = new ToastContentBuilder();
            if (!string.IsNullOrWhiteSpace(Title))
                builder.AddText(Title);

            if (!string.IsNullOrWhiteSpace(Content))
                builder.AddText(Content);

            if (!string.IsNullOrWhiteSpace(ImageURL))
                builder.AddHeroImage(new Uri(ImageURL));

            if (!string.IsNullOrWhiteSpace(IconURL))
                builder.AddAppLogoOverride(
                    new Uri(IconURL),
                    (RoundIcon.HasValue && RoundIcon.Value) ? ToastGenericAppLogoCrop.Circle : ToastGenericAppLogoCrop.Default);

            if (!string.IsNullOrEmpty(AudioURL))
            {
                builder.AddAudio(new Uri(AudioURL));
            }

            if (Buttons != null && Buttons.Count > 0)
            {
                Buttons.ForEach(btn =>
                {
                    ToastButton toAdd = new ToastButton();
                    toAdd.SetContent(btn.Content);
                    if (btn.Arguments != null && btn.Arguments.Count > 0)
                    {
                        btn.Arguments.Keys.ToList().ForEach(argKey =>
                        {
                            toAdd.AddArgument(argKey, btn.Arguments[argKey]);
                        });
                    }
                    builder.AddButton(toAdd);
                });
            }
            builder.Show();

            return _instance;
        }

        public async Task SendToastNotificationAsync(
            string? Title = default,
            string Message = default,
            string? NotificationType = default,
            TimeSpan? ShownTime = default,
            Action OnClick = default,
            Action OnClose = default)
        {
            if (_notificationManager == null) _notificationManager = new NotificationManager(Notifications.Wpf.Core.Controls.NotificationPosition.BottomRight);
            NotificationContent content = new NotificationContent();
            if (!string.IsNullOrWhiteSpace(Title)) content.Title = Title;
            if (!string.IsNullOrWhiteSpace(Message)) content.Message = Message;
            if (!string.IsNullOrWhiteSpace(NotificationType)) content.Type = Enum.Parse<NotificationType>(NotificationType);
            await _notificationManager.ShowAsync(content: content, expirationTime: ShownTime ?? TimeSpan.MaxValue, onClick: OnClick, onClose: OnClose);
        }


        #endregion

        #region Input Methods

        public Point GetMousePositionOnApp()
        {
            return Mouse.GetPosition(GetMainWindow());
        }

        public string OpenFile(string FileFilter = default)
        {

            OpenFileDialog dialog = new OpenFileDialog();
            if (FileFilter == default)
                dialog.Filter = "Tous les fichiers (*.*)|*.*";
            else
                dialog.Filter = string.Format("{0} File (*.{1})|*.{1}", FileFilter, FileFilter.ToLowerInvariant());
            var res = dialog.ShowDialog();
            if (res.HasValue && res.Value)
            {
                return dialog.FileName;
            }
            return string.Empty;
        }

        public string OpenImage()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = FileDialogHelper.GetImageFilter();
            var res = dialog.ShowDialog();
            if (res.HasValue && res.Value)
            {
                return dialog.FileName;
            }
            return string.Empty;
        }
        #endregion

        #region Logs Methods
        /// <summary>
        /// Registers a log
        /// </summary>
        /// <param name="level"><see cref="NLog.LogLevel"/> of the log</param>
        /// <param name="toLog">Object to log. Will be serialized to string using <see cref="object.ToString()"/> method</param>
        /// <param name="e">(Facultative) <see cref="Exception"/> to log</param>
        public Instance Log(LogLevel level, object toLog, Exception e = null)
        {
            if (e != null)
                logger.Log(level, e, toLog.ToString());
            else
                logger.Log(level, toLog.ToString());

            if (level > GetSettings().MinimumLogLevel)
            {
                if (e != null)
                {
                    GetFragment<ConsoleFragment>().WriteLine(toLog.ToString(), e, level.ToString());
                }
                else
                    GetFragment<ConsoleFragment>().WriteLine(toLog.ToString(), e, level.ToString());
            }

            return _instance;
        }

        /// <summary>
        /// Registers a log 
        /// </summary>
        /// <param name="Level">Level of log</param>
        /// <param name="ToLog">Object to log</param>
        /// <param name="Exception">Exception if any</param>
        public Instance Log(string Level, object ToLog, Exception Exception = null) => Log(LogLevel.FromString(Level), ToLog, Exception);

        #endregion

        #region Theming Methods

        /// <summary>
        /// Returns current theme accotrding to <see cref="AppSettings"/> values (<see cref="AppSettings.AppColor"/> and <see cref="AppSettings.DarkMode"/>)
        /// </summary>
        public Theme CurrentTheme
        {
            get
            {
                return ThemeManager.Current.Themes.Single(th => th.BaseColorScheme == (_settings.DarkMode ? ThemeManager.BaseColorDark : ThemeManager.BaseColorLight) && th.ColorScheme == (_settings.AppColor ?? "Blue"));
            }
        }

        /// <summary>
        /// Refreshes current app's theme according to what's in settings.
        /// </summary>
        public Instance RefreshTheme()
        {
            if (_mainWindowType != null)
                GetMainWindow().Cursor = Cursors.Wait;
            ThemeManager.Current.ChangeTheme(_app, CurrentTheme);
            SerializerHelper.Save(_settings);

            if (_mainWindowType != null)
                GetMainWindow().Cursor = Cursors.Arrow;

            return _instance;
        }

        public Instance SetTitle(string title)
        {
            _title = title;

            return _instance;
        }

        public string GetTitle()
        {
            return _title ?? Assembly.GetEntryAssembly().GetName().Name ?? "";
        }

        public Instance ToggleDarkMode()
        {
            _settings.DarkMode = !_settings.DarkMode;
            RefreshTheme();
            OnDarkModeToggled.Invoke(null, new DarkModeEventArgs() { DarkMode = _settings.DarkMode });
            return this;
        }

        #endregion

        #region Discord RPC
        public Instance EnableDiscordRPC(string AppID)
        {
            _rpcClient = new DiscordRpcClient(AppID);
            _rpcClient.Initialize();

            return _instance;
        }

        public Instance SetDiscordPresence(string PresenceMessage, bool WithTimeStamp = false, string presenceAssetLarge = null, string presenceAssetSmall = null)
        {
            if (_rpcClient == null) throw new NotInitializedException<DiscordRpcClient>("Discord Rich Presence Client not intialized !");
            if (_presence == null)
            {
                _presence = new RichPresence();
            }
            if (_presence.State != PresenceMessage) _presence.WithState(PresenceMessage);
            if (!string.IsNullOrWhiteSpace(presenceAssetSmall) || !string.IsNullOrWhiteSpace(presenceAssetLarge))
            {
                Assets a = new Assets();
                if (!string.IsNullOrWhiteSpace(presenceAssetSmall))
                {
                    a.SmallImageKey = presenceAssetSmall;
                }
                if (!string.IsNullOrWhiteSpace(presenceAssetLarge))
                {
                    a.LargeImageKey = presenceAssetLarge;
                }
                _presence.WithAssets(a);
            }
            _presence.WithState(PresenceMessage);
            if (WithTimeStamp) _presence.WithTimestamps(Timestamps.Now);
            _rpcClient.SetPresence(_presence);

            return this;
        }

        private void OnRichPresenceUpdate(object sender, ElapsedEventArgs e)
        {
            _rpcClient.SetPresence(_presence);
        }

        public Windows.Threading.Dispatcher GetDispatcher()
        {
            return _app.Dispatcher;
        }

        public object OpenFile<T>(string filter)
        {
            return SerializerHelper.Load<T>(OpenFile(filter));
        }

        public string GetAppVersionSimple()
        {
            Version version = Assembly.GetEntryAssembly().GetName().Version;
            return string.Format("v{0}.{1}.{2}-{3}", version.Major, version.Minor, version.Revision, version.Build);
        }

        public string GetAppVersion()
        {
            Version version = Assembly.GetEntryAssembly().GetName().Version;
            return string.Format("{0} v{1}.{2}.{3}-{4}", Assembly.GetEntryAssembly().GetName().Name, version.Major, version.Minor, version.Revision, version.Build);
        }

        #endregion

        #region Content Management

        /// <summary>
        /// Temporarily store Content. Do not use for permanent storage ! Instead use <see cref="Repository{T}"/>
        /// </summary>
        /// <param name="content">Content to store</param>
        /// <returns></returns>
        public Instance SetContent(object content)
        {
            if (_content == null) _content = new Dictionary<Type, object>();

            if (_content.ContainsKey(content.GetType())) _content[content.GetType()] = content;
            _content.Add(content.GetType(), content);
            return _instance;
        }

        /// <summary>
        /// Returns a stored content by it's type
        /// </summary>
        /// <typeparam name="T">Type of content to return</typeparam>
        /// <returns></returns>
        /// <exception cref="NotInitializedException{T}">Content was never initialized</exception>
        public T GetContent<T>()
        {
            if (_content == null) throw new NotInitializedException<T>("No content intialized Whatsoever");
            return (T)_content[typeof(T)];
        }

        /// <summary>
        /// Clears a stored content. Wipe the content list if empty
        /// </summary>
        /// <typeparam name="T">Type of content to clean</typeparam>
        /// <returns></returns>
        public Instance ClearContent<T>()
        {
            _content[typeof(T)] = null;
            if (_content.Count == 0) _content = null;
            return _instance;
        }

        /// <summary>
        /// Plays an audio file
        /// </summary>
        /// <param name="audioFilePath">Path of the audio file</param>
        public void PlayAudioAsync(string audioFilePath)
        {
            Dispatcher.CurrentDispatcher.BeginInvoke(() =>
            {
                var url = audioFilePath;
                using (var mf = new MediaFoundationReader(url))
                using (var wo = new WasapiOut())
                {
                    wo.Init(mf);
                    wo.Play();
                    while (wo.PlaybackState == PlaybackState.Playing)
                    {
                        Thread.Sleep(1000);
                    }
                }
            });
        }

        #endregion

        #endregion
    }
}
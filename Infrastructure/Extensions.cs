using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;

using Microsoft.Win32;

using ShadDev.Core.NET.Infrastructure;
using ShadDev.Core.NET.Infrastructure.Attributes;
using ShadDev.Core.NET.Infrastructure.Factory;
using ShadDev.Core.NET.UserControls;

namespace System
{
    /// <summary>
    /// Generic method extension for the Core project
    /// </summary>
    public static class Extensions
    {

        #region DependencyObjects

        /// <summary>
        /// Returns every logical children of a <see cref="DependencyObject"/>.
        /// </summary>
        /// <typeparam name="T">Type of <see cref="DependencyObject"/> to load</typeparam>
        /// <param name="depObj"><see cref="DependencyObject"/> to search in</param>
        /// <returns></returns>
        public static IEnumerable<T> FindLogicalChildren<T>(this DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindLogicalChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        /// <summary>
        /// Returns the first child of a <see cref="DependencyObject"/>
        /// </summary>
        /// <typeparam name="T">Type of <see cref="DependencyObject"/> to return</typeparam>
        /// <param name="depObj"><see cref="DependencyObject"/> to search in</param>
        /// <returns></returns>
        public static T FindLogicalChild<T>(this DependencyObject depObj)
        {
            return LogicalTreeHelper.GetChildren(depObj).OfType<T>().FirstOrDefault();
        }

        /// <summary>
        /// Recursively returns the first parent of the given type. Returns null if not found
        /// </summary>
        /// <typeparam name="T">Type to search</typeparam>
        /// <param name="depObj">Object to search from</param>
        /// <returns></returns>
        public static T FindFirstParent<T>(this DependencyObject depObj) where T : DependencyObject
        {
            DependencyObject parent = depObj;
            if (parent is Page) return BaseInstance.GetInstance().GetMainWindow().As<T>();
            if (parent == null) return null;
            if (parent is T) return (T)parent;
            else return LogicalTreeHelper.GetParent(depObj).FindFirstParent<T>();
        }

        public static IEnumerable<T> FindVisualChildren<T>(this DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null)
                yield return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                var child = VisualTreeHelper.GetChild(depObj, i);

                if (child != null && child is T)
                    yield return (T)child;

                foreach (T childOfChild in FindVisualChildren<T>(child))
                    yield return childOfChild;
            }
        }


        public static T? FindVisualChild<T>(this DependencyObject dep) where T : DependencyObject
        {
            if (dep == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dep); i++)
            {
                var child = VisualTreeHelper.GetChild(dep, i);
                if (child is T t) return t;
                var result = FindVisualChild<T>(child);
                if (result != null) return result;
            }
            return null;
        }

        #endregion

        #region Parsing

        /// <summary>
        /// Parse enum from Enum Value in string
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Type"></param>
        /// <returns></returns>
        public static T ParseEnum<T>(this string Type)
        {
            return (T)Enum.Parse(typeof(T), Type);
        }

        /// <summary>
        /// Returns description
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string Description(this object obj)
        {
            return obj.GetType().GetCustomAttribute<DescriptionAttribute>()?.Description;
        }

        /// <summary>
        /// Returns Enumeration from its description
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static T ParseEnumFromDescription<T>(this string value)
        {
            Type type = typeof(T);

            if (!type.IsEnum)
                throw new ArgumentException("Type must be an Enumeration !");

            var fields = type.GetFields();
            var field =
                fields.SelectMany(f => f.GetCustomAttributes<DescriptionAttribute>(),
                (f, a) => new { Field = f, Att = a }).SingleOrDefault(a => (a.Att).Description == value);

            return field == null ? default(T) : (T)field.Field.GetRawConstantValue();
        }

        /// <summary>
        /// Recursive type to check Base Type
        /// </summary>
        /// <param name="type">Type to investigate</param>
        /// <param name="targetType">Type to check</param>
        /// <returns></returns>
        public static bool Is(this Type type, Type targetType)
        {
            if (type.BaseType == targetType) return true;
            else
            {
                if (type.BaseType == typeof(object) || type.BaseType == null) return false;
                else
                    return type.BaseType.Is(targetType);
            }
        }

        /// <summary>
        /// Recursive type to check Base Type
        /// </summary>
        /// <param name="targetType">Type to investigate</param>
        /// <param name="obj">Object to check</param>
        /// <returns></returns>
        public static bool Is(this object obj, Type targetType) => obj.GetType().Is(targetType);

        /// <summary>
        /// Recursive type to check Base Type
        /// </summary>
        /// <param name="type"> Type to Check</param>
        /// <returns></returns>
        public static bool Is<T>(this Type type) => type.Is(typeof(T));

        /// <summary>
        /// Recursive type to check Base Type
        /// </summary>
        /// <param name="obj">Object to check</param>
        /// <returns></returns>
        public static bool Is<T>(this object obj) => obj.GetType().Is(typeof(T));

        public static string GetImageExtensions(this OpenFileDialog ofd)
        {
            return ImageCodecInfo.GetImageEncoders().Select(c => c.FilenameExtension.ToLowerInvariant()).Aggregate((c1, c2) => c1 + ";" + c2);
        }

        public static BitmapImage ToBitmapImage(this MemoryStream stream)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.StreamSource = stream;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }

        #endregion

        #region Attributes
        /// <summary>
        /// Returns the <see cref="FilePathAttribute"/>'s Path attribute of a type if one.
        /// </summary>
        /// <param name="inType">Type to load</param>
        /// <returns></returns>
        public static string GetFilePath(this Type inType)
        {
            return inType.GetCustomAttribute<FilePathAttribute>().Path;
        }

        public static FileType GetFileType(this Type inType)
        {
            return inType.GetCustomAttribute<FilePathAttribute>().FileType;
        }


        /// <summary>
        /// Check Error and return message if raised
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static IEnumerable<string> CheckError(this object obj)
        {
            foreach (PropertyInfo propertyInfo in obj.GetType().GetProperties())
            {
                ValidityAttribute attr = propertyInfo.GetCustomAttributes<ValidityAttribute>().FirstOrDefault();
                if (attr != null && !attr.IsNullable && string.IsNullOrWhiteSpace(propertyInfo.GetValue(obj)?.ToString()))
                    yield return attr.ErrorMessage;
            }
        }


        /// <summary>
        /// Returns the Localized Description
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string LocalizedDescription(this Enum en)
        {
            var enumType = en.GetType();
            var memberInfos = enumType.GetMember(en.ToString());
            var enumValueMemberInfo = memberInfos.FirstOrDefault(m => m.DeclaringType == enumType);
            var valueAttributes =
                  enumValueMemberInfo.GetCustomAttributes(typeof(LocalizedDescriptionAttribute), false);
            var description = ((LocalizedDescriptionAttribute)valueAttributes[0]).Description;
            return description;
        }

        /// <summary>
        /// Does the Type contains the Attribute <typeparamref name="T"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool ContainsAttribute<T>(this Type type) where T : Attribute
        {
            return type.GetCustomAttributes<T>().Any();
        }

        #endregion

        #region Windows and Fragments
        /// <summary>
        /// Sets <typeparamref name="T"/> in 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="depObj"></param>
        /// <param name="args"></param>
        public static void SetObjectContent<T>(this UserControl depObj, params object[] args) where T : UserControl
        {
            depObj.Content = BaseInstance.GetInstance().GetFragment<T>(args);
        }


        /// <summary>
        /// Returns the MetroWindow containing the UserControl
        /// </summary>
        /// <param name="inUc">UserControl to search window from</param>
        /// <returns></returns>
        public static MetroWindow GetWindow(this FrameworkElement inUc)
        {
            return inUc.FindFirstParent<MetroWindow>();
        }

        /// <summary>
        /// Shows a message asynchronously in the containing Window
        /// </summary>
        /// <param name="inUc"></param>
        /// <param name="Title"></param>
        /// <param name="Message"></param>
        /// <param name="Buttons"></param>
        /// <returns></returns>
        public static async Task<MessageBoxResult> ShowMessage(this FrameworkElement inUc, string Title = "", string Message = "", MessageBoxButton Buttons = MessageBoxButton.OK)
        {
            MessageDialogStyle dialogStyle;
            MetroDialogSettings settings;
            switch (Buttons)
            {
                case MessageBoxButton.OK:
                    dialogStyle = MessageDialogStyle.Affirmative;
                    settings = new MetroDialogSettings()
                    {
                        AffirmativeButtonText = "OK",
                    };
                    break;
                case MessageBoxButton.OKCancel:
                    dialogStyle = MessageDialogStyle.AffirmativeAndNegative;
                    settings = new MetroDialogSettings()
                    {
                        AffirmativeButtonText = "OK",
                        NegativeButtonText = "Cancel"
                    };
                    break;
                case MessageBoxButton.YesNoCancel:
                    dialogStyle = MessageDialogStyle.AffirmativeAndNegativeAndSingleAuxiliary;
                    settings = new MetroDialogSettings()
                    {
                        AffirmativeButtonText = "Yes",
                        NegativeButtonText = "No",
                        FirstAuxiliaryButtonText = "Cancel"
                    };
                    break;
                case MessageBoxButton.YesNo:
                    dialogStyle = MessageDialogStyle.AffirmativeAndNegative;
                    settings = new MetroDialogSettings()
                    {
                        AffirmativeButtonText = "Yes",
                        NegativeButtonText = "No"
                    };
                    break;
                default:
                    dialogStyle = MessageDialogStyle.Affirmative;
                    settings = null;
                    break;
            }

            var res = await inUc.GetWindow().ShowMessageAsync(Title, Message, dialogStyle, settings);

            switch (res)
            {
                case MessageDialogResult.Canceled:
                    return MessageBoxResult.Cancel;
                case MessageDialogResult.Negative:
                    return (Buttons == MessageBoxButton.OKCancel ? MessageBoxResult.Cancel : MessageBoxResult.No);
                case MessageDialogResult.Affirmative:
                    return (Buttons == MessageBoxButton.OK || Buttons == MessageBoxButton.OKCancel ? MessageBoxResult.OK : MessageBoxResult.Yes);
                case MessageDialogResult.FirstAuxiliary:
                    return MessageBoxResult.Cancel;
                default:
                    return MessageBoxResult.Cancel;

            }
        }

        public static async Task<MessageBoxResult> ShowMessage(this FrameworkElement inUC, string LocalizedTitleKey = null, string[] LocalizedTitleContent = null, string LocalizedMessageKey = null, string[] LocalizedMessageContent = null, MessageBoxButton Buttons = MessageBoxButton.OK)
        {
            return await ShowMessage(
                //FrameworkElement
                inUC,
                //Title
                string.Format(BaseInstance.GetInstance().GetLocalizedStringFromKey(LocalizedTitleKey), LocalizedTitleContent),
                //Message
                string.Format(BaseInstance.GetInstance().GetLocalizedStringFromKey(LocalizedMessageKey), LocalizedMessageContent),
                Buttons: Buttons);
        }

        /// <summary>
        /// Shows an input message in the containing window
        /// </summary>
        /// <param name="inUc"></param>
        /// <param name="Title"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        public static async Task<string> ShowInput(this FrameworkElement inUc, string Title = "", string Message = "")
        {
            return await inUc.GetWindow().ShowInputAsync(Title, Message);
        }



        /// <summary>
        /// Shows an input message in the containing window
        /// </summary>
        /// <param name="inUc"></param>
        /// <param name="Title"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        public static async Task<string> ShowPassword(this FrameworkElement inUc, string Title = "", string Message = "")
        {
            return await inUc.GetWindow().ShowInputAsync(Title, Message);
        }

        public static void SetEditMode(this FrameworkElement inUc, bool EditMode = false)
        {
            IEnumerable<UIElement> elements = inUc.FindLogicalChildren<UIElement>().Where(element => element.GetType() != typeof(Button) || element.GetType() != typeof(StackPanel));
            elements.ToList().ForEach(element =>
            {
                element.IsEnabled = EditMode;
            });
        }

        public static async Task<bool> ShowLogin(this FrameworkElement inUc, string Title = "", string Message = "", string Username = "", string Password = "")
        {
            bool isLocked = true;
            do
            {
                bool IsUsernameCorrect = false;
                bool IsPasswordCorrect = false;
                var res = await inUc.GetWindow().ShowLoginAsync(Title, Message, new LoginDialogSettings() { EnablePasswordPreview = true });

                if (Username != string.Empty && res.Username == Username) IsUsernameCorrect = true;
                if (res.Password == string.Empty) return false;
                if (res.Password == Password) return true;

                if (Username != string.Empty) isLocked = !(IsUsernameCorrect && !IsPasswordCorrect);
                else isLocked = !IsPasswordCorrect;
            } while (isLocked);
            return true;
        }

        /// <summary>
        /// Generic popup to Discard changes
        /// </summary>
        /// <param name="inUC">UserControl to call from</param>
        /// <returns></returns>
        public static async Task<bool> DiscardChanges(this FrameworkElement inUC)
        {
            return await inUC.ShowMessage("Abandon Modifications", "You are about to abandon modifications. Are you sure ?", MessageBoxButton.YesNo) == MessageBoxResult.Yes;
        }

        public static async Task<MessageBoxResult> ShowDelete(this FrameworkElement inUC, string toDelete)
        {
            return await ShowMessage(inUC, "Delete item", string.Format("You are about to delete {0}. Are you sure ?", toDelete));
        }

        public static T GetFragment<T>(this object obj, params object[] args) where T : UserControl
        {
            return BaseInstance.GetInstance().GetFragment<T>(args);
        }

        public static T GetFactory<T>(this object obj) where T : IFactory
        {
            return BaseInstance.GetInstance().GetFactory<T>();
        }
        #endregion

        #region Value Manipulation
        /// <summary>
        /// Inits a <see cref="CategorySettings"/> control
        /// </summary>
        /// <param name="inSettings"><see cref="CategorySettings"/> to initialize</param>
        public static void InitValue(this CategorySettings inSettings)
        {
            if (inSettings.userControl is CheckBox ckx)
                ckx.IsChecked = (bool)inSettings.controlValue;
            else if (inSettings.userControl is ComboBox cbx)
                cbx.SelectedItem = inSettings.controlValue;
            else if (inSettings.userControl is ToggleSwitch toggle)
                toggle.IsOn = (bool)inSettings.controlValue;
            else if (inSettings.userControl is TextBox txt)
                txt.Text = inSettings.controlValue?.ToString();
            else if (inSettings.userControl is PasswordBox pbx)
                pbx.Password = inSettings.controlValue?.ToString();
            else if (inSettings.userControl is SearchBox sbx)
                sbx.FileName = inSettings.controlValue?.ToString();
            else if (inSettings.userControl is BrowseFolder bfd)
                bfd.SelectedFolderPath = inSettings.controlValue?.ToString();
            else if (inSettings.userControl is BrowseFile bfl)
                bfl.SelectedFilePath = inSettings.controlValue?.ToString();
            else if (inSettings.userControl is Button btn)
            {
                btn.Click += (RoutedEventHandler)inSettings.controlValue;
                btn.Content = inSettings.controlDescription;
            }
        }

        /// <summary>
        /// Returns the Week number based on current culture
        /// </summary>
        /// <param name="date">Date to get the Week number from</param>
        /// <returns></returns>
        public static int GetWeekOfYear(this DateTime date)
        {
            CultureInfo culture = CultureInfo.CurrentUICulture;
            Globalization.Calendar cal = culture.Calendar;
            return cal.GetWeekOfYear(date, culture.DateTimeFormat.CalendarWeekRule, culture.DateTimeFormat.FirstDayOfWeek);
        }

        /// <summary>
        /// Returns the first day in week for a given DateTime based on current culture
        /// </summary>
        /// <param name="date">Date to get first day of week from</param>
        /// <returns></returns>
        public static DateTime GetFirstDayOfWeek(this DateTime date)
        {
            CultureInfo cultureInfo = CultureInfo.CurrentCulture;
            DayOfWeek firstDay = cultureInfo.DateTimeFormat.FirstDayOfWeek;
            DateTime firstDayInWeek = date.Date;
            while (firstDayInWeek.DayOfWeek != firstDay)
                firstDayInWeek = firstDayInWeek.AddDays(-1);

            return firstDayInWeek;
        }

        /// <summary>
        /// Returns the last day of week from a given DateTime based on current culture
        /// </summary>
        /// <param name="date">Date to get last day of week from</param>
        /// <returns></returns>
        public static DateTime GetLastDayOfWeek(this DateTime date)
        {
            if (date == default) return default;
            date = date.AddDays(7);
            DateTime lastDayInWeek = date.GetFirstDayOfWeek();
            lastDayInWeek = lastDayInWeek.AddDays(-1);
            return lastDayInWeek;
        }

        /// <summary>
        /// Returns the first day of the month from the given date
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static DateTime GetFirstDayOfMonth(this DateTime date)
        {
            return date.AddDays(-(date.Day - 1));
        }

        /// <summary>
        /// Returns the last day of the month from the given date
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static DateTime GetLastDayOfMonth(this DateTime date)
        {
            return date.GetFirstDayOfMonth().AddMonths(1).AddDays(-1);
        }

        /// <summary>
        /// Returns the first day of the year from the given date
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static DateTime GetFirstDayOfYear(this DateTime date)
        {
            return new DateTime(date.Year, 1, 1);
        }

        /// <summary>
        /// Returns the last day of the year from the given date
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static DateTime GetLastDayOfYear(this DateTime date)
        {
            return new DateTime(date.Year, 12, 31);
        }

        /// <summary>
        /// Returns true if a DateTime is before this DateTime
        /// </summary>
        /// <param name="inDateTime">This DateTime</param>
        /// <param name="toCompare">DateTime to compare</param>
        /// <returns></returns>
        public static bool IsBefore(this DateTime inDateTime, DateTime toCompare)
        {
            return inDateTime < toCompare;
        }

        /// <summary>
        /// Returns true if a DateTime is after this DateTime
        /// </summary>
        /// <param name="inDateTime">This DateTime</param>
        /// <param name="toCompare">DateTime to compare</param>
        /// <returns></returns>
        public static bool IsAfter(this DateTime inDateTime, DateTime toCompare)
        {
            return inDateTime > toCompare;
        }

        /// <summary>
        /// Gets next day occurence of
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="nextDayOccurence"></param>
        /// <returns></returns>
        public static DateTime NextOccurence(this DateTime startDate, DayOfWeek nextDayOccurence)
        {
            return startDate.AddDays((((int)nextDayOccurence - (int)startDate.DayOfWeek + 7) % 7) + 1);
        }

        /// <summary>
        /// Serialize a bitmap image as an byte array
        /// </summary>
        /// <param name="bi">Bitmap Image to Serialize</param>
        /// <returns></returns>
        public static byte[] Serialize(this BitmapImage bi)
        {
            byte[] data;
            JpegBitmapEncoder encoder = new JpegBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bi));
            using (MemoryStream ms = new MemoryStream())
            {
                encoder.Save(ms);
                data = ms.ToArray();
            }
            return data;
        }

        /// <summary>
        /// Deserialize a byte array into a Bitmap Image 
        /// </summary>
        /// <param name="Data"></param>
        /// <returns></returns>
        public static BitmapImage AsBitmapImage(this byte[] Data)
        {
            return (BitmapImage)new ImageSourceConverter().ConvertFrom(Data);
        }

        /// <summary>
        /// Crops a string if given length is overpassed
        /// </summary>
        /// <param name="inString">Given String</param>
        /// <param name="length">Length needed</param>
        /// <returns></returns>
        public static string CropString(this string inString, int length)
        {
            if (inString.Length > length)
            {
                return inString.Substring(0, length - 3) + "...";
            }
            else
                return inString;
        }

        /// <summary>
        /// Serialize a file into Byte Array
        /// </summary>
        /// <param name="filePath">Origin File's path</param>
        /// <returns></returns>
        public static byte[] SerializeFile(this string filePath)
        {
            using (var ms = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                return File.ReadAllBytes(filePath);
            }
        }

        /// <summary>
        /// Deserialize a file from a Byte Array
        /// </summary>
        /// <param name="Data">Byte Array to unserialize</param>
        /// <param name="filePath">Destination's FilePath</param>
        public static void DeserializeFile(this byte[] Data, string filePath)
        {

            File.WriteAllBytes(filePath, Data);
        }

        /// <summary>
        /// Converts a Bitmap to a BitmapSource
        /// </summary>
        /// <param name="bitmap"></param>
        /// <returns></returns>
        public static BitmapSource ConvertToBitmapSource(this System.Drawing.Bitmap bitmap)
        {
            var bitmapData = bitmap.LockBits(
                new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height),
                System.Drawing.Imaging.ImageLockMode.ReadOnly, bitmap.PixelFormat);

            var bitmapSource = BitmapSource.Create(
                bitmapData.Width, bitmapData.Height,
                bitmap.HorizontalResolution, bitmap.VerticalResolution,
                PixelFormats.Bgr24, null,
                bitmapData.Scan0, bitmapData.Stride * bitmapData.Height, bitmapData.Stride);

            bitmap.UnlockBits(bitmapData);

            return bitmapSource;
        }

        /// <summary>
        /// Converts a System.Windows.<see cref="System.Windows.Point"/> to a System.Drawing.<see cref="System.Drawing.Point"/>
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public static System.Drawing.Point ConvertToDrawingPoint(this System.Windows.Point point)
        {
            return new Drawing.Point((int)point.X, (int)point.Y);
        }

        /// <summary>
        /// Converts a System.Drawing.<see cref="System.Drawing.Point"/> to a System.Windows.<see cref="System.Windows.Point"/>
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public static System.Windows.Point ConvertToWindowsPoint(this System.Drawing.Point point)
        {
            return new Windows.Point(point.X, point.Y);
        }

        public static string FormatTimeSpan(this TimeSpan ts)
        {
            string hours = Math.Floor(ts.TotalHours) > 0 ? Math.Floor(ts.TotalHours) + " heure" + (ts.TotalHours > 1 ? "s" : "") : "";
            string minutes = ts.Minutes > 0 ? ts.Minutes + " minute" + (ts.Minutes > 1 ? "s" : "") : "";
            string seconds = ts.Seconds > 0 ? ts.Seconds + " seconde" + (ts.Seconds > 1 ? "s" : "") : "";

            if (ts.TotalSeconds == 0) seconds = "0 seconde";

            string TimeSpanFormat = hours;
            TimeSpanFormat += (!string.IsNullOrWhiteSpace(minutes) && !string.IsNullOrWhiteSpace(TimeSpanFormat) ? ", " : "") + minutes;
            TimeSpanFormat += (!string.IsNullOrWhiteSpace(seconds) && !string.IsNullOrWhiteSpace(TimeSpanFormat) ? ", " : "") + seconds;
            return TimeSpanFormat;
        }

        public static bool IsList(this object o)
        {
            if (o == null) return false;
            return o is IList &&
                   o.GetType().IsGenericType &&
                   o.GetType().GetGenericTypeDefinition().IsAssignableFrom(typeof(List<>));
        }

        public static bool IsDictionary(this object o)
        {
            if (o == null) return false;
            return o is IDictionary &&
                   o.GetType().IsGenericType &&
                   o.GetType().GetGenericTypeDefinition().IsAssignableFrom(typeof(Dictionary<,>));
        }

        public static bool SafeContains(this object obj1, object obj2)
        {
            if (obj1 == null || obj2 == null) return false;

            bool toReturn = false;
            if (obj1.IsList())
            {
                foreach (object obj in (List<object>)obj1)
                {
                    if (obj.SafeContains(obj2))
                        toReturn = true;
                }
            }

            if (obj1.IsDictionary())
            {
                Dictionary<object, object> objDict = (Dictionary<object, object>)obj1;
                foreach (object objKey in objDict.Keys)
                {
                    if (objDict[objKey].SafeContains(obj2))
                        toReturn = true;
                }
            }
            toReturn = obj1.ToString().ToUpperInvariant().Contains(obj2.ToString().ToUpperInvariant());
            return toReturn;
        }

        public static bool SafeAny<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
        {
            if (source == null) return false;

            if (predicate == null) return false;

            foreach (TSource element in source)
            {
                if (predicate(element))
                {
                    return true;
                }
            }

            return false;
        }

        public static BitmapImage? LoadImageFromFile(this string Path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Path)) return null;

                if (!File.Exists(Path)) return null;

                var bitmap = new BitmapImage();
                using (var stream = File.OpenRead(Path))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    bitmap.Freeze();
                }

                return bitmap;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
            catch (NotSupportedException)
            {
                return null;
            }
        }

        /// <summary>
        /// Cast an object as another class
        /// </summary>
        /// <typeparam name="T">Object to return</typeparam>
        /// <param name="obj">Object to cast</param>
        /// <returns></returns>
        public static T? As<T>(this object obj) where T : class
        {
            return obj as T;
        }

        /// <summary>
        /// Tries to cast an object as another class
        /// </summary>
        /// <typeparam name="T">Object to return</typeparam>
        /// <param name="obj">Object to cast</param>
        /// <param name="objRet">Object to return</param>
        /// <returns>Succeeded ?</returns>
        public static bool TryAs<T>(this object obj, out T? objRet) where T : class
        {
            try
            {
                objRet = obj as T;
                return true;
            }
            catch
            {
                objRet = null;
                return false;
            }
        }

        #endregion

        #region HamburgerMenu
        public static Uri GetNavigationUri(this Type type)
        {
            if (type.GetCustomAttribute<NavigationAttribute>() != null)
                return type.GetCustomAttribute<NavigationAttribute>().NavigateDestination;
            else
                return default(Uri);
        }

        public static Type GetNavigationType(this Type type)
        {
            if (type.GetCustomAttribute<NavigationAttribute>() != null)
                return type.GetCustomAttribute<NavigationAttribute>().NavigateType;
            else
                return default(Type);
        }

        #endregion

        public static bool IsURL(this string inString)
        {
            return Uri.IsWellFormedUriString(inString, UriKind.RelativeOrAbsolute);
        }

        public static bool IsFolder(this string inPath)
        {
            System.IO.FileAttributes attr = System.IO.File.GetAttributes(inPath);
            return ((attr & System.IO.FileAttributes.Directory) == System.IO.FileAttributes.Directory);
        }

        public static bool IsFile(this string inPath)
        {
            System.IO.FileAttributes attr = System.IO.File.GetAttributes(inPath);
            return !((attr & System.IO.FileAttributes.Directory) == System.IO.FileAttributes.Directory);
        }

        public static bool IsNetworkDrive(this string inPath)
        {
            return System.IO.DriveInfo.GetDrives().Where(d => d.DriveType == System.IO.DriveType.Network).Select(d => d.Name)
                .Contains(System.IO.Path.GetPathRoot(inPath));
        }

        public static string GetUNCPath(this string inPath)
        {
            if (!IsNetworkDrive(inPath))
            {
                return inPath;
            }
            StringBuilder sb = new StringBuilder(512);
            int size = sb.Capacity;

            // look for the {LETTER}: combination ...
            if (inPath.Length > 2 && inPath[1] == ':')
            {
                // don't use char.IsLetter here - as that can be misleading
                // the only valid drive letters are a-z && A-Z.
                char c = inPath[0];
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    int error = WNetGetConnection(inPath.Substring(0, 2),
                        sb, ref size);
                    if (error == 0)
                    {
                        DirectoryInfo dir = new DirectoryInfo(inPath);

                        string path = System.IO.Path.GetFullPath(inPath)
                            .Substring(System.IO.Path.GetPathRoot(inPath).Length);
                        return System.IO.Path.Combine(sb.ToString().TrimEnd(), path);
                    }
                }
            }
            return inPath;
        }

        public static string ConvertFilePath(this string inPath)
        {
            string tempPath = inPath;
            tempPath = tempPath.Replace(@"{DATA}\", @"{ROOT}\Data\");
            tempPath = tempPath.Replace(@"{ROOT}\", AppDomain.CurrentDomain.BaseDirectory);
            return tempPath;
        }

        [DllImport("mpr.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int WNetGetConnection(
            [MarshalAs(UnmanagedType.LPTStr)] string localName,
            [MarshalAs(UnmanagedType.LPTStr)] StringBuilder remoteName,
            ref int length);
    }
}
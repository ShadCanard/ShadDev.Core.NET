using MahApps.Metro.Controls;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ShadDev.Core.NET.Infrastructure.Hamburger
{

    /// <summary>
    /// Base view model for the shell.
    /// </summary>
    public class ShellViewModelBase : BindableBase
    {
        /// <summary>
        /// Collection of application menus.
        /// </summary>
        private static readonly ObservableCollection<MenuItem> AppMenu = new ObservableCollection<MenuItem>();

        /// <summary>
        /// Collection of application options menus.
        /// </summary>
        private static readonly ObservableCollection<MenuItem> AppOptionsMenu = new ObservableCollection<MenuItem>();

        /// <summary>
        /// Gets the menu items.
        /// </summary>
        public ObservableCollection<MenuItem> Menu => AppMenu;

        /// <summary>
        /// Gets the options menu items.
        /// </summary>
        public ObservableCollection<MenuItem> OptionsMenu => AppOptionsMenu;

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellViewModelBase"/> class.
        /// </summary>
        public ShellViewModelBase()
        {
        }

        /// <summary>
        /// Adds a menu item to the menu.
        /// </summary>
        /// <param name="menuItem">The menu item to add.</param>
        public void AddMenuItem(MenuItem menuItem)
        {
            this.Menu.Add(menuItem);
        }

        /// <summary>
        /// Adds a menu item to the options menu.
        /// </summary>
        /// <param name="menuItem">The menu item to add.</param>
        public void AddOptionsItem(MenuItem menuItem)
        {
            this.OptionsMenu.Add(menuItem);
        }

        /// <summary>
        /// Adds a menu item to the menu with the specified icon, label, navigation type, and destination.
        /// </summary>
        /// <param name="Icon">The icon of the menu item.</param>
        /// <param name="Label">The label of the menu item.</param>
        /// <param name="NavigationType">The navigation type of the menu item.</param>
        /// <param name="NavigationDestination">The navigation destination of the menu item.</param>
        public void AddMenuItem(object Icon, string Label, Type NavigationType, Uri NavigationDestination)
        {
            AddMenuItem(new MenuItem()
            {
                Icon = Icon,
                Label = Label,
                NavigationType = NavigationType,
                NavigationDestination = NavigationDestination
            });
        }

        /// <summary>
        /// Adds a menu item to the options menu with the specified icon, label, navigation type, and destination.
        /// </summary>
        /// <param name="Icon">The icon of the menu item.</param>
        /// <param name="Label">The label of the menu item.</param>
        /// <param name="NavigationType">The navigation type of the menu item.</param>
        /// <param name="NavigationDestination">The navigation destination of the menu item.</param>
        public void AddOptionsItem(object Icon, string Label, Type NavigationType, Uri NavigationDestination)
        {
            AddOptionsItem(new MenuItem()
            {
                Icon = Icon,
                Label = Label,
                NavigationType = NavigationType,
                NavigationDestination = NavigationDestination
            });
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MahApps.Metro.Controls;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows;

namespace ShadDev.Core.NET.Infrastructure
{
    public static class SearchboxHelper
    {
        public static void SetSearchBox<T>(this TextBox searchBox, ListView Target) where T : ISearchable
        {
            TextBoxHelper.SetWatermark(searchBox, "Rechercher...");
            TextBoxHelper.SetUseFloatingWatermark(searchBox, true);
            searchBox.Height = 42;
            searchBox.VerticalContentAlignment = System.Windows.VerticalAlignment.Center;
            searchBox.KeyUp += (s, e) =>
            {
                Dispatcher.CurrentDispatcher.BeginInvoke(() =>
                {
                    string search = searchBox.Text;
                    var result = Instance.GetInstance().GetRepository<T>().Search(search);
                    Target.ItemsSource = result;
                    Target.Items.Refresh();
                });
            };
        }
    }
}

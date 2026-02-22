using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure
{
    public abstract class BaseViewModel<T> : BaseViewModel where T : BaseLabel
    {
        public required T Label { get; set; }

        public BaseViewModel()
        {
            Load();
        }

        public new void Load()
        {
            Label = Activator.CreateInstance<T>();
        }
    }

    public abstract class BaseViewModel : BindableBase, IViewModel
    {

        public CultureInfo CurrentCulture { get { return CultureInfo.CurrentCulture; } set { CultureInfo.CurrentCulture = value; } }

        public BaseViewModel()
        {
            Load();
        }

        public void Load()
        {
            //Pas de chargement spécifique
        }
    }
}

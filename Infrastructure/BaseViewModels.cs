using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure
{
    public abstract class BaseViewModel<T> : BindableBase, IViewModel where T : BaseLabel
    {
        public T Label { get; set; }

        public BaseViewModel()
        {
            Load();
        }

        public void Load()
        {
            Label = Activator.CreateInstance<T>();
        }
    }

    public abstract class BaseViewModel : BindableBase, IViewModel
    {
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

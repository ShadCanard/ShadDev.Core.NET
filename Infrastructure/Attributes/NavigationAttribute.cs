using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Attributes
{

    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class NavigationAttribute : Attribute
    {
        private readonly Type _navigateType;

        private readonly string _navigateDestination;

        private readonly UriKind _navigateDestinationKind;
        public NavigationAttribute(Type Type, string Destination, UriKind DestinationKind = UriKind.RelativeOrAbsolute)
        {
            _navigateType = Type;
            string AssemblyName = System.Reflection.Assembly.GetAssembly(Type).FullName.Split(',').First();
            string ComponentFile = Type.FullName.Replace(AssemblyName + ".", "").Replace('.', '/');
            Destination = $"pack://application:,,,/{ AssemblyName};component/{ ComponentFile }.xaml";
            _navigateDestination = Destination;
            _navigateDestinationKind = DestinationKind;
        }

        public Type NavigateType
        {
            get { return _navigateType; }
        }

        public Uri NavigateDestination
        {
            get { return new Uri(_navigateDestination, _navigateDestinationKind); }
        }
    }
}

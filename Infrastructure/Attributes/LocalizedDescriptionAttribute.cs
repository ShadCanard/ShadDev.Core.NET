using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Attributes
{
    [System.AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
    public sealed class LocalizedDescriptionAttribute : Attribute
    {
        readonly string resourceKey;

        public LocalizedDescriptionAttribute(string resourceKey)
        {
            this.resourceKey = resourceKey;
        }

        public string Description
        {
            get
            {
                return Instance.GetInstance().GetLocalizedStringFromKey(resourceKey);
            }
        }
    }
}

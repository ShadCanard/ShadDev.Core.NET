using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Attributes
{
    [System.AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
    public sealed class ValidityAttribute : Attribute
    {
        private readonly bool _isNullable;
        private readonly string _errorMessage;

        public ValidityAttribute(bool IsNullable, string ErrorMessage)
        {
            _isNullable = IsNullable;
            _errorMessage = ErrorMessage;
        }

        public string ErrorMessage { get { return _errorMessage; } }

        public bool IsNullable { get { return _isNullable; } }
    }
}

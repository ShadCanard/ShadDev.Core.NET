using System;

namespace ShadDev.Core.NET.Infrastructure.Attributes
{
    /// <summary>
    /// Sets the attribute to shutdown the app
    /// </summary>
    [System.AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    sealed class FatalExceptionAttribute : Attribute
    {
    }
}

using System;

namespace ShadDev.Core.NET.Infrastructure.Attributes
{
    /// <summary>
    /// Use this attribute when a window must not be stored (and therefore be destroyed when closed)
    /// </summary>
    [System.AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class DisposeWindowAttribute : Attribute
    {
        public DisposeWindowAttribute() { }
    }
}

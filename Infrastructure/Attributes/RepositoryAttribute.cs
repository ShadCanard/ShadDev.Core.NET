using System;

namespace ShadDev.Core.NET.Infrastructure.Attributes
{
    /// <summary>
    /// Sets a class as a repository
    /// </summary>
    [System.AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
    public sealed class RepositoryAttribute : Attribute
    {
        public RepositoryAttribute()
        {
        }
    }
}

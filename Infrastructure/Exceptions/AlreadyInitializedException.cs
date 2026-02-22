using System;

using ShadDev.Core.NET.Infrastructure.Attributes;

namespace ShadDev.Core.NET.Infrastructure.Exceptions
{
    /// <summary>
    /// Throws an already initialized error of type.
    /// [FATAL] Will shutdown the app.
    /// </summary>
    /// <typeparam name="T">Type already initialized</typeparam>
    [FatalException]
    public class AlreadyInitializedException<T> : Exception
    {
        Type type = typeof(T);
        public AlreadyInitializedException() { }
        public AlreadyInitializedException(string message) : base(message) { }
        public AlreadyInitializedException(string message, Exception inner) : base(message, inner) { }
    }
}

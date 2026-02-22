using System;

using ShadDev.Core.NET.Infrastructure.Attributes;

namespace ShadDev.Core.NET.Infrastructure.Exceptions
{

    /// <summary>
    /// Throws a not initialized error of type.
    /// [FATAL] Will shutdown the app.
    /// </summary>
    /// <typeparam name="T">Type already initialized</typeparam>
    [FatalException]
    public class NotInitializedException<T> : Exception
    {
        Type Type = typeof(T);

        public NotInitializedException() { }
        public NotInitializedException(string message) : base(message) { }
        public NotInitializedException(string message, Exception inner) : base(message, inner) { }
    }
}

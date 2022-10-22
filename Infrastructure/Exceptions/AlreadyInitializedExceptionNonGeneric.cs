using System;

namespace ShadDev.Core.NET.Infrastructure.Exceptions
{
    /// <summary>
    /// Throws an Already Initialized Exception
    /// </summary>
    [Serializable]
    public class AlreadyInitializedException : Exception
    {
        private Type type;

        public AlreadyInitializedException(Type type) { this.type = type; }
        public AlreadyInitializedException(string message) : base(message) { }
        public AlreadyInitializedException(string message, Exception inner) : base(message, inner) { }
        protected AlreadyInitializedException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}

using System;

namespace ShadDev.Core.NET.Infrastructure
{
    /// <summary>
    /// Args of a Repository Event
    /// </summary>
    public class RepositoryEventArgs : EventArgs
    {
        /// <summary>
        /// Repository raising the event
        /// </summary>
        public IRepository Repository { get; set; }

        /// <summary>
        /// Type of event that raised
        /// </summary>
        public RepositoryEventType EventType { get; set; }

        /// <summary>
        /// Raising constructor
        /// </summary>
        /// <param name="repository">Repository Raising</param>
        /// <param name="eventType">Event Raising</param>
        public RepositoryEventArgs(IRepository repository, RepositoryEventType eventType)
        {
            Repository = repository;
            EventType = eventType;
        }
    }
}

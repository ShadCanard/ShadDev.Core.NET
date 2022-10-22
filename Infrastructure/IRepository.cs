using System;

namespace ShadDev.Core.NET.Infrastructure
{
    /// <summary>
    /// Interface for repositories.
    /// </summary>
    public interface IRepository
    {
        /// <summary>
        /// Event that triggers when there is a modification in the event list
        /// </summary>
        event EventHandler<RepositoryEventArgs> RepositoryEditedEvent;

        /// <summary>
        /// Save Method
        /// </summary>
        void SaveEdit();

    }
}

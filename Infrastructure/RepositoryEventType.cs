namespace ShadDev.Core.NET.Infrastructure
{
    /// <summary>
    /// Type of event raised from Repository
    /// </summary>
    public enum RepositoryEventType
    {
        /// <summary>
        /// Something has been added to the Repository
        /// </summary>
        ADD, 
        /// <summary>
        /// Something has been removed from the Repository
        /// </summary>
        REMOVE, 
        /// <summary>
        /// Something has been edited on the Repository
        /// </summary>
        EDIT
    }
}

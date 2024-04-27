namespace ShadDev.Core.NET.Infrastructure.Entities
{
    public interface IFullyAuditedEntity<T> : IAuditedEntity<T>, IHasDeletionTime, ISoftDelete
    {
    }
}
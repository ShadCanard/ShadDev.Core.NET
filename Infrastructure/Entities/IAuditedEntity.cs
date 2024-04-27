namespace ShadDev.Core.NET.Infrastructure.Entities
{
    public interface IAuditedEntity<T> : ICreationAuditedEntity<T>, IHasModificationTime
    {
    }
}
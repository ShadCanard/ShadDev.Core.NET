namespace ShadDev.Core.NET.Infrastructure.Entities
{
    public interface ISoftDelete
    {
        public bool IsDeleted { get; set; }
    }
}
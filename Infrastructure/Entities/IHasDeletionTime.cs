using System;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    public interface IHasDeletionTime
    {
        public DateTime? DeletionTime { get; set; }
    }
}
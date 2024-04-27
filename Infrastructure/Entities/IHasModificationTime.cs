using System;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    public interface IHasModificationTime
    {
        public DateTime? ModificationDateTime { get; set; }
    }
}
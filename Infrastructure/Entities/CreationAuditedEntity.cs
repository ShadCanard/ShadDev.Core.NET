using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    [Serializable]
    public abstract class CreationAuditedEntity<T> : Entity<T>, ICreationAuditedEntity<T>
    {
        public DateTime CreationTime { get ; set ; }
    }
}

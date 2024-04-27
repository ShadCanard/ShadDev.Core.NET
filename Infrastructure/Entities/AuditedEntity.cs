using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    [Serializable]
    public abstract class AuditedEntity<T> : CreationAuditedEntity<T>, IAuditedEntity<T>
    {
        public DateTime? ModificationDateTime { get; set; }
    }
}

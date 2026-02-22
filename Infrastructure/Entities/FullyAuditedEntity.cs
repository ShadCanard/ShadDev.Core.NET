using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    [Serializable]
    public abstract class FullyAuditedEntity<T> : AuditedEntity<T>, IFullyAuditedEntity<T>
    {
        [JsonProperty("deletionTime")]
        public DateTime? DeletionTime { get; set; }
        public bool IsDeleted { get; set; }
    }
}

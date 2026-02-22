using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    [Serializable]
    public abstract class AuditedEntity<T> : CreationAuditedEntity<T>, IAuditedEntity<T>
    {
        [JsonProperty("lastModified")]
        public DateTime? ModificationDateTime { get; set; }
    }
}

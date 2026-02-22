using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    [Serializable]
    public abstract class Entity<T> : IEntity<T>
    {
        [JsonProperty("id")]
        public T Id { get; set; }

        public abstract bool GetByID(object ID);
        public abstract bool Search(string wordToSearch);
    }
}

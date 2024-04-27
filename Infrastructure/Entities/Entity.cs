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
        public T Id { get; set; }

        public abstract bool GetByID(object ID);
        public abstract bool Search(string wordToSearch);
    }
}

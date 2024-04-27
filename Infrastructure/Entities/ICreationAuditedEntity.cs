using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    public interface ICreationAuditedEntity<T> : IEntity<T>, IHasCreationTime
    {
    }
}

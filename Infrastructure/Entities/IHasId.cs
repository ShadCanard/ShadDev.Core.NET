using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Entities
{
    public interface IHasId
    {
        /// <summary>
        /// Does the object have this ID ?
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        bool GetByID(object ID);
    }
}

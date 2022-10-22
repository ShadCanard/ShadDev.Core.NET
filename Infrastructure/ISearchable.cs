using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure
{
    /// <summary>
    /// Interface for searchable objects in repository
    /// </summary>
    public interface ISearchable
    {
        /// <summary>
        /// Is the object containing searched values ?
        /// </summary>
        /// <param name="wordToSearch"></param>
        /// <returns></returns>
        bool Search(string wordToSearch);

        /// <summary>
        /// Does the object have this ID ?
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        bool ByID(object ID);
    }
}

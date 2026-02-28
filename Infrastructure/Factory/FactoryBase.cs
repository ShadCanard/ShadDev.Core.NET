using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure.Factory
{
    public abstract class FactoryBase<T> : IFactory
    {

        /// <summary>
        /// Repository of type <see cref="T"/>
        /// </summary>
        private Repository<T> _repository;
        
        /// <summary>
        /// Returns the Repository of type <see cref="T"/>
        /// </summary>
        protected Repository<T> Repository
        {
            get
            {
                if (_repository == null) _repository = ShadDev.Core.NET.Infrastructure.BaseInstance.GetInstance().GetRepository<T>();
                return _repository;
            }
        }
    }

    public abstract class FactoryBase : IFactory
    {

    }
}

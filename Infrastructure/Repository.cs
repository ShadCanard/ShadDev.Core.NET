using System;
using System.Collections.Generic;
using System.Linq;

using NLog;

using ShadDev.Core.NET.Infrastructure.Entities;

namespace ShadDev.Core.NET.Infrastructure
{

    /// <summary>
    /// Generic repository
    /// </summary>
    /// <typeparam name="T">Type of class to be used in the repository</typeparam>
    public class Repository<T> : IRepository
    {
        /// <summary>
        /// Event that occurs when the Repository is Updated (Edit, Remove, Add)
        /// </summary>
        public event EventHandler<RepositoryEventArgs> RepositoryEditedEvent;

        /// <summary>
        /// List of T
        /// </summary>
        private List<T> _list;

        /// <summary>
        /// Returns a list of <see cref="T"/>
        /// </summary>
        /// <returns></returns>
        public List<T> List()
        {
            if (_list == null) _list = Load();
            if (_list == null) _list = new List<T>();
            if (typeof(T).GetInterfaces().Contains(typeof(ISoftDelete)))
            {
                _list = _list.Cast<ISoftDelete>().Where(x => !x.IsDeleted).Cast<T>().ToList();
            }
            return _list;
        }

        /// <summary>
        /// Adds a range of elements. Triggers RepositoryEditedEvent
        /// </summary>
        /// <param name="listToAdd">Elements to add</param>
        public void AddRange(List<T> listToAdd)
        {
            List().AddRange(listToAdd);
            Save();
            RepositoryEditedEvent?.Invoke(this, new RepositoryEventArgs(this, RepositoryEventType.ADD));
        }

        /// <summary>
        /// Loads the repository
        /// </summary>
        /// <returns></returns>
        public List<T> Load()
        {
            List<T> toLoad = SerializerHelper.Load<List<T>>(typeof(T).GetFilePath());
            if (toLoad != null)
                BaseInstance.GetInstance().Log(LogLevel.Trace, string.Format("Loading {0} Repository", typeof(T).Name));
            return toLoad;
        }

        /// <summary>
        /// Saves the Repository when there's an edition. Triggers RepositoryEditedEvent
        /// </summary>
        public void SaveEdit()
        {
            Save();
            RepositoryEditedEvent?.Invoke(this, new RepositoryEventArgs(this, RepositoryEventType.EDIT));
        }

        /// <summary>
        /// Saves the repository
        /// </summary>
        internal void Save()
        {
            SerializerHelper.Save(List(), typeof(T).GetFilePath());
        }

        /// <summary>
        /// Adds an object to the Repository. Triggers RepositoryEditedEvent
        /// </summary>
        /// <param name="toAdd">Object to add</param>
        public void Add(T toAdd)
        {
            if (toAdd.GetType().GetInterfaces().Contains(typeof(IHasId)))
            {
                if (toAdd.GetType()?.BaseType?.GenericTypeArguments.First() == typeof(Guid))
                {
                    toAdd.As<Entity<Guid>>().Id = Guid.NewGuid();
                }
            }

            if (toAdd.GetType().GetInterfaces().Contains(typeof(IHasCreationTime)))
            {
                toAdd.As<IHasCreationTime>().CreationTime = DateTime.Now;
            }
            List().Add(toAdd);
            Save();
            RepositoryEditedEvent?.Invoke(toAdd, new RepositoryEventArgs(this, RepositoryEventType.ADD));
        }

        /// <summary>
        /// Adds a collection of objects to the Repository. Triggers RepositoryEditedEvent
        /// </summary>
        /// <param name="toAdd">List of objects to Add</param>
        public void Add(ICollection<T> toAdd)
        {
            //Récupération du type d'items de la collection
            var type = toAdd.GetType().GenericTypeArguments.First();

            //Vérification du IHasId
            if (type.GetInterfaces().Contains(typeof(IHasId)))
            {
                //Vérification du type d'ID en tant que Guid
                if (type.BaseType.GenericTypeArguments.First() == typeof(Guid))
                {
                    toAdd.ToList().Cast<Entity<Guid>>().ToList().ForEach(t => t.Id = Guid.NewGuid());
                }
                if (type.GetInterfaces().Contains(typeof(IHasCreationTime)))
                {
                    toAdd.ToList().Cast<IHasCreationTime>().ToList().ForEach(t => t.CreationTime = DateTime.Now);
                }
                //Cast en Entity<Guid>
            }
            List().AddRange(toAdd);
            RepositoryEditedEvent?.Invoke(toAdd, new RepositoryEventArgs(this, RepositoryEventType.ADD));
            Save();
        }

        /// <summary>
        /// Removes an object from the Repository. Triggers RepositoryEditedEvent
        /// </summary>
        /// <param name="toRemove">Object to remove</param>
        public void Remove(T toRemove)
        {
            if (toRemove.GetType().GetInterfaces().Contains(typeof(IHasDeletionTime)))
            {
                toRemove.As<IHasDeletionTime>().DeletionTime = DateTime.Now;
            }
            if (toRemove.GetType().GetInterfaces().Contains(typeof(ISoftDelete)))
            {
                toRemove.As<ISoftDelete>().IsDeleted = true;
            }
            else
            {
                List().Remove(toRemove);
            }
            Save();
            RepositoryEditedEvent?.Invoke(toRemove, new RepositoryEventArgs(this, RepositoryEventType.REMOVE));
        }

        /// <summary>
        /// Removes a collection of items from the Repository. Triggers RepositoryEditedEvent
        /// </summary>
        /// <param name="toRemove">List of objects to remove</param>
        public void Remove(ICollection<T> toRemove)
        {
            foreach (T item in toRemove)
            {
                List().Remove(item);
            }
            Save();
            RepositoryEditedEvent?.Invoke(toRemove, new RepositoryEventArgs(this, RepositoryEventType.REMOVE));
        }

        /// <summary>
        /// Searches within the objects
        /// </summary>
        /// <param name="SearchString"></param>
        /// <param name="Separator"></param>
        /// <returns></returns>
        public IEnumerable<T> Search(string SearchString, char Separator = ' ')
        {
            if (!typeof(T).GetInterfaces().Any(i => i.Name == "ISearchable")) throw new NotImplementedException("Object must implement ISearchable Interface !");

            var searchList = SearchString.Split(Separator);

            IEnumerable<ISearchable> Result = List().Cast<ISearchable>();
            foreach (string searchWord in searchList)
            {
                Result = Result.Where(l => l.Search(searchWord));
            }
            return Result.Cast<T>();
        }

        public bool Any(Func<T, bool> predicate)
        {
            return List().Any(predicate);
        }

        public bool Any()
        {
            return List().Any();
        }

        /// <summary>
        /// Searches an object by its ID
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public T ByID(object ID)
        {
            if (!typeof(T).GetInterfaces().Any(i => i.Name == "IHasId")) throw new NotImplementedException("Object must implement IHasId Interface !");

            IEnumerable<IHasId> Result = List().Cast<IHasId>();
            Result = Result.Where(obj => obj.GetByID(ID));
            if (Result.ToList().Count > 1) throw new NotImplementedException("Mupltiple objects found, object must have a unique ID !");
            else return Result.Cast<T>().FirstOrDefault();
        }

    }
}

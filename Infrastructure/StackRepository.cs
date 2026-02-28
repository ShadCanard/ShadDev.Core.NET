using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;

namespace ShadDev.Core.NET
{
    /// <summary>
    /// Represents an entry stored in the <see cref="StackRepository"/>.
    /// This type holds a reference to a <see cref="UserControl"/>, its position in the stack,
    /// a unique identifier and an optional name.
    /// </summary>
    internal class StackItem
    {
        /// <summary>
        /// The control instance associated with this stack item.
        /// </summary>
        public UserControl? Control { get; set; }

        /// <summary>
        /// The numeric position used to order items in the stack.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// A unique identifier for this stack item.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Optional name for the stack item. Names should be unique within the repository.
        /// </summary>
        public string? Name { get; set; }
    }

    /// <summary>
    /// Provides a simple in-memory repository of <see cref="StackItem"/> instances.
    /// The repository exposes methods to add, find and remove controls by id, name or position.
    /// Note: this is a lightweight, non-thread-safe implementation intended for UI scenarios.
    /// </summary>
    public class StackRepository
    {
        private List<StackItem>? _stackItems;

        /// <summary>
        /// Initializes a new instance of the <see cref="StackRepository"/> class.
        /// </summary>
        public StackRepository()
        {
            _stackItems ??= [];
        }

        /// <summary>
        /// Adds a new control to the repository.
        /// </summary>
        /// <param name="control">The <see cref="UserControl"/> instance to add.</param>
        /// <param name="Name">A unique name for the control.</param>
        /// <param name="guid">An optional GUID to associate with the item. If not provided a new GUID will be generated.</param>
        /// <param name="Position">The position to store the control at. Use -1 to append at the end.</param>
        /// <exception cref="Exception">Thrown when the requested position, name or id is already used by another control.</exception>
        public void Add(UserControl control, string Name, Guid guid = default, int Position = -1)
        {
            _stackItems ??= [];

            int position = Position;
            if (_stackItems.Select(p => p.Position).Any(p => p == position) && position != -1)
                throw new Exception($"Position {position} is already occupied by another control.");
            if (_stackItems.Select(p => p.Name).Any(p => p == Name))
                throw new Exception($"Name {Name} is already occupied by another control.");
            if (_stackItems.Select(p => p.Id).Any(p => p == guid))
                throw new Exception($"Id {guid} is already occupied by another control.");

            if (position == -1)
            {
                position = (_stackItems.Count == 0 ? 0 : _stackItems.Max(s => s.Position)) + 1;
            }

            _stackItems.Add(new StackItem { Control = control, Position = position, Id = Guid.NewGuid(), Name = Name });
        }

        /// <summary>
        /// Finds a control by its unique identifier.
        /// </summary>
        /// <param name="id">The GUID of the desired item.</param>
        /// <returns>The <see cref="UserControl"/> if found; otherwise <c>null</c>.</returns>
        public UserControl Find(Guid id)
        {
            return _stackItems.FirstOrDefault(s => s.Id == id).Control;
        }

        /// <summary>
        /// Finds a control by its name.
        /// </summary>
        /// <param name="Name">The name associated with the item.</param>
        /// <returns>The <see cref="UserControl"/> if found; otherwise <c>null</c>.</returns>
        public UserControl Find(string Name)
        {
            return _stackItems.FirstOrDefault(s => s.Name == Name).Control;
        }

        /// <summary>
        /// Finds a control by its position in the stack.
        /// </summary>
        /// <param name="Position">The numeric position.</param>
        /// <returns>The <see cref="UserControl"/> if found; otherwise <c>null</c>.</returns>
        public UserControl Find(int Position)
        {
            return _stackItems.FirstOrDefault(s => s.Position == Position).Control;
        }

        /// <summary>
        /// Returns the control stored at the highest position value.
        /// </summary>
        /// <returns>The last <see cref="UserControl"/> by position; otherwise <c>null</c>.</returns>
        public UserControl FindLast()
        {
            int maxControls = _stackItems.Max(s => s.Position);
            return _stackItems.FirstOrDefault(s => s.Position == maxControls).Control;
        }

        /// <summary>
        /// Removes items that match the provided identifier.
        /// </summary>
        /// <param name="id">The id to remove.</param>
        public void Remove(Guid id)
        {
            _stackItems.RemoveAll(s => s.Id == id);
        }

        /// <summary>
        /// Removes items that match the provided name.
        /// </summary>
        /// <param name="Name">The name to remove.</param>
        public void Remove(string Name)
        {
            _stackItems.RemoveAll(s => s.Name == Name);
        }

        /// <summary>
        /// Removes items that match the provided position.
        /// </summary>
        /// <param name="Position">The position to remove.</param>
        public void Remove(int Position)
        {
            _stackItems.RemoveAll(s => s.Position == Position);
        }

        /// <summary>
        /// Clears all items from the repository.
        /// </summary>
        public void ClearStack()
        {
            _stackItems.Clear();
        }
    }
}

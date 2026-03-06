using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    public class Repository<T> where T : ICloneable, IComparable<T>
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        public void Remove(T item) => _items.Remove(item);

        public void Sort() => _items.Sort();

        public IReadOnlyList<T> GetAll() => _items.AsReadOnly();
    }
}

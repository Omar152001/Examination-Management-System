using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Repository<T> where T : ICloneable, IComparable<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public void Sort()
        {
            items.Sort();
        }

        public List<T> GetAll()
        {
            return items;
        }
    }
}

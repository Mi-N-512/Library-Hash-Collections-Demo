using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashTables
{
    class SortedDictionary<Tkey, Tvalue> where Tkey : IComparable<Tkey>
    {
        private SortedList<Tkey, Tvalue> sortedList;
        public SortedDictionary()
        {
            sortedList = new SortedList<Tkey, Tvalue>();
        }

        //Add an item
        public void Add(Tkey key, Tvalue value)
        {
            if (sortedList.ContainsKey(key))
            {
                throw new ArgumentException($"An element with the same key already exists. {key}");
            }
            sortedList.Add(key, value);
        }

        //remomve method
        public void Remove(Tkey key)
        {
            if (!sortedList.ContainsKey(key))
            {
                throw new KeyNotFoundException($"The key was not found. {key}");
            }
            sortedList.Remove(key);
        }

        //check if key exists
        public bool ContainsKey(Tkey key)
        {
            return sortedList.ContainsKey(key);
        }

        public Tvalue Get(Tkey key)
        {
            if (!sortedList.ContainsKey(key))
            {
                throw new KeyNotFoundException($"The key was not found. {key}");
            }
            return sortedList[key];
        }

        //print method
        public void Print()
        {
            foreach (var kvp in sortedList)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }
        }

        public int Count()
        {
            return sortedList.Count;
        }

    }
}

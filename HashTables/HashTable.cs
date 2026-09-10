using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace HashTables
{
    class HashTable<Tkey, Tvalue>
    {
        private class HashNode
        {
            public Tkey key { get; }//The key is immutable
            public Tvalue Value { get; set; }
            public HashNode Next { get; set; }
            public HashNode(Tkey key, Tvalue value)
            {
                this.key = key;
                this.Value = value;
                this.Next = null;
            }
        }

        private const int INITIAL_CAPACITY = 10;
        private LinkedList<HashNode>[] buckets;
        private int size;
        private float loadfactor; //Determines when to resize the hash table

        public HashTable()
        {
            this.buckets = new LinkedList<HashNode>[INITIAL_CAPACITY];
            this.size = 0;
            this.loadfactor = 0.8f; //Resize when 80% full
        }

        //Genererate hash code and bucket index
        private int GetBucketIndex(Tkey key)
        {
            int hashcode = key.GetHashCode();
            return Math.Abs(hashcode) % buckets.Length;
        }

        //Insert a new key pair
        public void Insert(Tkey key, Tvalue value)
        {
            int bucketIndex = GetBucketIndex(key);
            if (buckets[bucketIndex] == null)
            {
                buckets[bucketIndex] = new LinkedList<HashNode>();
            }
            //Check if the key already exists, if so update the value
            foreach (var node in buckets[bucketIndex])
            {
                if (node.key.Equals(key))
                {
                    node.Value = value;
                    return;
                }
            }
            //Key does not exist, add a new node
            HashNode newNode = new HashNode(key, value);
            buckets[bucketIndex].AddLast(newNode);
            size++;
            //Check load factor and resize if necessary
            if ((float)size / buckets.Length > loadfactor)
            {
                Resize();
            }
        }

        //Resize the hashtable
        private void Resize()
        {
            var oldBuckets = buckets;
            int newCapacity = buckets.Length * 2;
            buckets = new LinkedList<HashNode>[newCapacity];
            size = 0; //Reset size and reinsert nodes
            foreach (var bucket in oldBuckets) //Loop through each bucket
            {
                if (bucket != null)
                {
                    foreach (var node in bucket)//Loop through each bucket
                    {
                        Insert(node.key, node.Value);
                    }
                }
            }


        }

        //Delete a value
        public void Delete(Tkey key)
        {
            int bucketIndex = GetBucketIndex(key);
            if (buckets[bucketIndex] == null) return; //Key does not exist
            HashNode prev = null;
            foreach (var node in buckets[bucketIndex])
            {
                if (node.key.Equals(key))
                {
                    if (prev == null)
                    {
                        buckets[bucketIndex].RemoveFirst();
                    }
                    else
                    {
                        prev.Next = node.Next;
                        buckets[bucketIndex].Remove(node);
                    }
                    size--;
                    return;
                }
                prev = node;
            }
        }

        //Lookup the value of the key
        public Tvalue Lookup(Tkey key)
        {
            int bucketIndex = GetBucketIndex(key);
            if (buckets[bucketIndex] == null) throw new KeyNotFoundException("Key not found");
            foreach (var node in buckets[bucketIndex])
            {
                if (node.key.Equals(key))
                {
                    return node.Value;
                }
            }
            throw new KeyNotFoundException("Key not found");
        }

        //Print the hash table
        public void Print()
        {
            for (int i = 0; i < buckets.Length; i++)
            {
                if (buckets[i] != null)
                {
                    Console.Write($"Bucket {i}: ");
                    foreach (var node in buckets[i])
                    {
                        Console.Write($"[{node.key}: {node.Value}] -> ");
                    }
                    Console.WriteLine("null");
                }
            }
        }
    }
}

namespace HashTables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var HashTable = new HashTable<string, int>();
            HashTable.Insert("Apple", 1);
            HashTable.Insert("Banana", 2);
            HashTable.Insert("Orange", 3);
            HashTable.Insert("Grapes", 4);
            HashTable.Print();

            SortedDictionary<string, int> sortedDictionary = new SortedDictionary<string, int>();
            sortedDictionary.Add("Car", 1);
            sortedDictionary.Add("Boat", 2);
            sortedDictionary.Add("Helecopter", 3);
            sortedDictionary.Add("Bike", 4);
            sortedDictionary.Print();

            //Inbuit Hashset
            HashSet<string> hashSet = new HashSet<string>();
            //Inbuilt sorted set
            SortedSet<string> sortedSet = new SortedSet<string>();

            //add element to hash set
            hashSet.Add("Appl" +
                "e");
            hashSet.Add("Juice");
            hashSet.Add("Mango");

            Console.WriteLine("HashSet elements:");
            foreach (var item in hashSet)
            {
                Console.WriteLine(item);
            }

            //add element to sorted set
            sortedSet.Add("Bmw");
            sortedSet.Add("Audi");
            sortedSet.Add("Mercedes");
            sortedSet.Add("Ferrari");
            Console.WriteLine("SortedSet elements:");
            foreach (var item in sortedSet)
            {
                Console.WriteLine(item);
            }

            //add method also returns a boolean indicating if the item was added or not
            bool isAdded = hashSet.Add("Apple"); // false, as "Apple" already exists
            Console.WriteLine($"Was 'Apple' added again? {isAdded}");
            //remove method
            bool isRemoved = hashSet.Remove("Juice"); // true, as "Juice" was present
            Console.WriteLine($"Was 'Juice' removed? {isRemoved}");
            //check if an item exists
            bool containsMango = hashSet.Contains("Mango"); // true

            // Union example
            HashSet<string> hashset1 = new HashSet<string> { "Elem_1", "Elem_2", "Elem_3" };
            hashSet.UnionWith(hashset1);

            Console.WriteLine("\nHashSet after UnionWith operation:");
            foreach (var item in hashSet)
            {
                Console.WriteLine(item);
            }

            // InBuilt Dictionary for comparison
            Dictionary<string, int> dictionary = new Dictionary<string, int>
            {
                { "Dog", 1 },
                { "Cat", 2 },
                { "Bird", 3 }
            };

            Console.WriteLine("\nDictionary elements:");
            foreach (var kvp in dictionary)
            {
                Console.WriteLine($"{kvp.Key} : {kvp.Value}");
            }



            //InBuilt Dictionary for comparison
            //HashTable hashTable = new HashTable();
            //Dictionary<string, int> dictionary = new Dictionary<string, int>();
        }
    }
}

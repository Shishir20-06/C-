using System;
using System.Collections;
    internal class Program
    {
        static void Main(string[] args)
        {
        ArrayList fruits = new ArrayList();
        fruits.Add("Apple");
        fruits.Add("Banana");
        fruits.Add("Cherry");
        fruits.Insert(1, "Mango");
        fruits.Remove("Banana");
        Console.WriteLine("Fruits in the list:");
        foreach(string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }
        Console.WriteLine("Total fruits: " + fruits.Count);
        Console.ReadLine();
    }
    }


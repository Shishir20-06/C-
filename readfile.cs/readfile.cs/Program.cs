using System;
using System.IO;

    class Program
    {
        static void Main(string[] args)
        {
        string filePath = "example.txt";
        string textToWrite= "Hello, World!";
        File.WriteAllText(filePath, textToWrite);
        string readText = File.ReadAllText(filePath);
        Console.WriteLine("Text written to file successfully:");
        string readText = File.ReadAllText(filePath);
        Console.WriteLine("Text read from file:" + readText);
        Console.WriteLine("File Path:" + Path.GetFullPath(filePath));
        Console.WriteLine("File Exists:" + File.Exists(filePath));
        Console.ReadKey();
    }
  }

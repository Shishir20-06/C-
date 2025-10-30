using System;
    internal class Program
    {
        static void Main(string[] args)
        {
        String name="Welcome to C# programming";
        Console.WriteLine("Length: "+name.Length);
        Console.WriteLine("Upper Case: "+name.ToUpper());
        Console.WriteLine("Lower Case: "+name.ToLower());
        Console.WriteLine("Substring: "+name.Substring(11,2));
        Console.WriteLine("Index of C#: "+name.IndexOf("C#"));
        Console.ReadKey();
    }
    }


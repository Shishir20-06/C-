using System;
using System.Globalization;
    internal class Program
    {
        static void Main(string[] args)
        {
        double number= 1234.56;
        int interger = 1234;
        Console.WriteLine("Currency format:" + number.ToString("C", new CultureInfo("en-IN")));
        Console.WriteLine("Decimal format:" + number.ToString("D5"));
        Console.WriteLine("Exponential format:" + number.ToString("E"));
        Console.WriteLine("Fixed-point format:" + number.ToString("F"));
        Console.WriteLine("Genral format:" + number.ToString("G"));
        Console.WriteLine("Number fromat:" + number.ToString("N"));
        Console.WriteLine("Percent format:" + number.ToString("P"));
        Console.WriteLine("Round-trip format:" + number.ToString("R"));
        Console.WriteLine("Hexadecimal format:" + interger.ToString("X"));
        Console.ReadKey();
    }
    }


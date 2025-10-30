using System;
using System.Collections;
    class Program
    {
        static void Main(string[] args)
        {
        Console.WriteLine("Enter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());
        int sum = num1 + num2;
        Console.WriteLine("Sum : " + sum);
        Console.ReadLine();
    }
    }
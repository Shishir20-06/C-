using System;
class Calculator
{
        public int add(int a, int b)
        {
            return a + b;
        }
        public int multipy(int a, int b)
        {
            return a * b;
        }
        class program
        {
            static void Main(string[] args)
            {
                Calculator calc = new Calculator();
                Console.WriteLine("Sum: " + calc.add(5, 10));
                Console.WriteLine("Product: " + calc.multipy(5, 10));
                Console.ReadLine();
            }
        }
    }

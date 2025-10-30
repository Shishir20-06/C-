using System;
class MathOps
{
    public int Add(int a, int b)
    {
        return a + b;
    }
    public double Add(double a, double b)
    {
        return a + b;
    }
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }
}
    internal class Program
    {
        static void Main(string[] args)
        {
        MathOps math = new MathOps();
            Console.WriteLine("Add(int, int): " + math.Add(2, 3));
            Console.WriteLine("Add(double, double): " + math.Add(2.5, 3.5));
            Console.WriteLine("Add(int, int, int): " + math.Add(1, 2, 3));
            Console.ReadKey();
    }
    }


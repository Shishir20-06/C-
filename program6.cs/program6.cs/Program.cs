using System;

class program
{
    public string name;
    public void SetName(string n)
    {
        name = n;
    }
}
class Employee : program
{
    public int Empid;
    public void SetEmpid(int id)
    {
        Empid = id;
    }
}
class Manager : Employee
{
    public string Department;
    public void SetDept(string d)
    {
        Department = d;
    }

    public void Display()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Employee ID: " + Empid);
        Console.WriteLine("Department: " + Department);
    }
}
class Program
{
    static void Main(string[] args)
    {
        Manager mgr = new Manager();
        mgr.SetName("Alice");
        mgr.SetEmpid(101);
        mgr.SetDept("HR");
        mgr.Display();
    }
}
using System;
class student
{
    string name;
    int roll;
    public student()
    {
        name = "Meg";
        roll = 101;
    }
    public student(string n, int r)
    {
        name = n;
        roll = r;
    }
    public void display()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Roll: " + roll);
    }
    class program
    {
        static void Main(string[] args)
        {
            student s1 = new student();
            student s2 = new student("Sam", 102);
            s1.display();
            s2.display();
        }
    }
}


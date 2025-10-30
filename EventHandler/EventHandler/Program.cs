using System;
    class Student
    {
        public string name { get; set; }
        public int Marks { get; set; }
        public event EventHandler HighScore;
        public void Checkresult()
        {
            if(Marks>90)
            {
                if(HighScore!=null)
                    HighScore(this,EventArgs.Empty);
            }
        }
    }
    class Program1
    {
        static void ShowMessage(object sender,EventArgs e)
        {
            Student s = (Student)sender;
            Console.WriteLine($"Congratulations {s.name} for scoring {s.Marks} marks");
        }
        static void Main(string[] args)
        {
            Student s1=new Student(){name="John",Marks=95};
            Student s2=new Student(){name="Smith",Marks=85};
            s1.HighScore += ShowMessage;
            s2.HighScore += ShowMessage;
            s1.Checkresult();
            s2.Checkresult();
            Console.ReadLine();
        }
    }


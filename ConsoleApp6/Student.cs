using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Student
    {
        public string Name { get; set; }
        public int ID { get; set; }

        public Student(string name, int id)
        {
            Name = name;
            ID = id;
        }
        public void OnExamStarted(object sender, ExamEventArgs e)
        {
            if(sender is Exam exam && exam != null && exam.Mode==ExamMode.Starting)
            {
                Console.WriteLine($"Student {Name} notified: Exam started for subject {e.Subject.Name}");
            }
        }
    }
}

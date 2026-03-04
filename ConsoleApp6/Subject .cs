using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Subject
    {
        public string Name { get; set; }
        public List<Student> EnrolledStudents { get; set; }

        public List<Exam> Exams { get; set; }

        public Subject(string _Name) 
        {
            Name = _Name;
            EnrolledStudents = new List<Student>();
            Exams = new List<Exam>();
        }

        public void Enroll(Student student)
        {
            if (!EnrolledStudents.Contains(student))
            {
                EnrolledStudents.Add(student);
            }
        }

        public void NotifyStudents(Exam exam)
        {
            foreach (Student student in EnrolledStudents)
            {
                exam.ExamStarted += student.OnExamStarted;
            }
        }

        public override string ToString()
        {
            return $"{this.Name}";
        }
    }
}

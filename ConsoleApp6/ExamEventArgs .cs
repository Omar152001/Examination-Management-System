using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class ExamEventArgs : EventArgs
    {
        public Subject Subject { get;}
        public Exam Exam { get;}
        public ExamEventArgs(Exam exam, Subject subject)
        {
            Exam = exam;
            Subject = subject;
        }
    }

}

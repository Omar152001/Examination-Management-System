using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Timers;
using System.Xml.Linq;

namespace ConsoleApp6
{
    public abstract class Exam : IComparable<Exam> , ICloneable 
    {

        public delegate void ExamStartedHandler(object sender, ExamEventArgs e);

        public int Time {  get; set; }
        public int NumberOfQuestions { get {return Questions.Count; } }
        public List<Question> Questions { get; set; }
        public Dictionary<Question, AnswerList> QuestionAnswerDictionary { get; set; }
        public Subject Subject { get; set; }
        public ExamMode Mode { get; set; }

        public Exam(int _Time, List<Question> _Questions,Subject _Subject, ExamMode _Mode)
        {
            Time = _Time;
            Questions = _Questions;
            QuestionAnswerDictionary = new Dictionary<Question, AnswerList>();
            Subject = _Subject;
            Subject.Exams.Add(this);
            Mode = _Mode;
        }

        public abstract void ShowExam();
        public virtual void Start()
        {
            Mode = ExamMode.Starting;
            Subject.NotifyStudents(this);
            Console.WriteLine("Exam Started");
            OnExamStarted();
        }
        public virtual void Finish()
        {
            Mode= ExamMode.Finished;
            Console.WriteLine("Exam Finished");
            int score = CorrectExam();
            Console.WriteLine($"Score = {score}");
        }
        public int CorrectExam()
        {
            int score = 0;
            foreach (var item in QuestionAnswerDictionary)
            {
                if (item.Key.CheckAnswer(item.Value))
                {
                    score+=item.Key.Marks;
                }
            }
            return score;
        }

        public override string ToString()
        {
            return $"Time: {Time}, NumberOfQuestions: {NumberOfQuestions}, Subject: {Subject}, Mode: {Mode}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Exam other && obj != null)
            {
                return Time == other.Time && NumberOfQuestions == other.NumberOfQuestions;
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Time,NumberOfQuestions);
        }

        public int CompareTo(Exam? other)
        {
            if(other == null)
            {
                return 1;
            }
            if (this.Time != other.Time)
            {
                return this.Time.CompareTo(other.Time);
            }
            else
            {
                return this.NumberOfQuestions.CompareTo(other.NumberOfQuestions);
            }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }



        public event ExamStartedHandler ExamStarted;
        protected virtual void OnExamStarted()
        {
            ExamStarted?.Invoke(this, new ExamEventArgs(this,Subject));
        }
    }
}

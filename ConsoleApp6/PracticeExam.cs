using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class PracticeExam : Exam
    {
        public PracticeExam(int _Time, List<Question> _Questions, Subject _Subject, ExamMode _Mode) : base(_Time, _Questions, _Subject, _Mode)
        {
        }
        public override void ShowExam()
        {
            Console.WriteLine("Practice Exam:");
            foreach (var question in Questions)
            {
                Console.WriteLine(question);
            }
        }
        //o Show student answers
        //o Show correct answers
        //o Show final grade


        public override void Finish()
        {
            base.Finish();

            Console.WriteLine("\n--- Practice Exam Review ---");
            Console.WriteLine("Student Answers:");
            foreach (var item in QuestionAnswerDictionary)
            {
                foreach (var ans in item.Value.answers)
                {
                    Console.WriteLine(ans);
                }
                Console.WriteLine("------------------");
            }

            Console.WriteLine("Correct Answers:");
            foreach (var item in QuestionAnswerDictionary)
            {
                foreach (var correct in item.Key.CorrectAnswers.answers)
                {
                    Console.WriteLine(correct);
                }
                Console.WriteLine("------------------");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class FinalExam : Exam
    {
        public FinalExam(int _Time, List<Question> _Questions, Subject _Subject, ExamMode _Mode) : base(_Time, _Questions, _Subject, _Mode)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine("Final Exam:");
            foreach (var question in Questions)
            {
                Console.WriteLine(question);
            }
        }
        /// <summary>
        /// /o	Show only questions and student answers
        //o DO NOT show correct answers
        /// </summary>
        public override void Finish()
        {
            base.Finish();

            Console.WriteLine("\n--- Final Exam Review ---");
            Console.WriteLine("Student Answers:");
            foreach (var item in QuestionAnswerDictionary)
            {
                Console.WriteLine($"Question: {item.Key.Body}");
                foreach (var ans in item.Value.answers)
                {
                    Console.WriteLine(ans);
                }
                Console.WriteLine("------------------");
            }
        }
    }
}

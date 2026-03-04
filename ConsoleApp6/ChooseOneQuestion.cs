using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string _header, string _body, int _marks, AnswerList _answers, AnswerList _CorrectAnswers) : base(_header, _body, _marks, _answers, _CorrectAnswers)
        {
            if (Answers.Count<2)
            {
                throw new ArgumentException("Must have multiple answers");
            }
            if(CorrectAnswers.Count!=1)
            {
                throw new ArgumentException("Must have exactly one answer");
            }
        }

        public override bool CheckAnswer(AnswerList studentAnswers)
        {
            if (studentAnswers.Count != 1)
            {
                return false;
            }
            return studentAnswers[0].Equals(CorrectAnswers[0]);
        }

        public override void display()
        {
            Console.WriteLine(base.ToString());
            for (int i = 0; i < Answers.Count; i++)
            {
                Console.WriteLine(Answers[i]);
            }
        }
    }
}

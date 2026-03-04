using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(string _header, string _body, int _marks, AnswerList _answers, AnswerList _CorrectAnswers) : base(_header, _body, _marks, _answers, _CorrectAnswers)
        {
            if (Answers.Count < 2)
            {
                throw new ArgumentException("Must have multiple answers");
            }
            if (CorrectAnswers.Count < 2)
            {
                throw new ArgumentException("Must choose many answers");
            }
        }

        public override bool CheckAnswer(AnswerList studentAnswers)
        {
            int cnt=0;
            if (studentAnswers.Count < 2 || studentAnswers.Count > Answers.Count)
            {
                return false;
            }
            for (int i = 0; i < studentAnswers.Count; i++)
            {
                if (studentAnswers[i].Equals(CorrectAnswers[i]))
                {
                    cnt++;
                }
            }
            if (cnt==CorrectAnswers.Count)
            {
                return true;
            }
            else
            {
                return false;
            }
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

using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

namespace ConsoleApp6
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string _header, string _body, int _marks, AnswerList _answers, AnswerList _CorrectAnswers) : base(_header, _body, _marks, _answers, _CorrectAnswers)
        {
            if (_answers.Count != 2)
            {
                throw new ArgumentException("T/F must have Two Answers Available for chooseing");
            }
            if(_CorrectAnswers.Count !=1)
            {
                throw new ArgumentException("Correct Answer for T/F Questions must be one");
            }
        }

        public override bool CheckAnswer(AnswerList studentAnswers)
        {
            if(studentAnswers.Count != 1)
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

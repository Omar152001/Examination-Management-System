using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public abstract class Question
    {
        public string Header { get;}
        public string Body { get;}
        public int Marks { get;}
        public AnswerList Answers { get;}
        public AnswerList CorrectAnswers { get;}

        public Question(string _header,string _body,int _marks,AnswerList _answers,AnswerList _CorrectAnswers)
        {
            if(_marks<0)
            {
                throw new ArgumentException();
            }
            if (_header == null || _body == null)
            {
                throw new ArgumentException();
            }
            Header = _header;
            Body = _body;
            Marks = _marks;
            Answers = _answers;
            CorrectAnswers = _CorrectAnswers;
        }

        public abstract void display();
        public abstract bool CheckAnswer(AnswerList studentAnswers);

        public override string ToString()
        {
            return $"{Header}/{Body}/{Marks}";
            ;
        }
        public override bool Equals(object? obj)
        {
            if (obj is Question other)
            {
                return Header == other.Header && Body == other.Body && Marks == other.Marks;
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Header, Body, Marks);
        }


    }
}

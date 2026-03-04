using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ConsoleApp6
{
    public class AnswerList
    {
        public List<Answer> answers { get; set; }

        public AnswerList()
        {
            answers = new List<Answer>();
        }
        public int Count { get { return answers.Count; } }

        public void Add(Answer _Answer)
        {
            if(_Answer == null)
            {
                throw new ArgumentNullException("No Null Available");
            }
            answers.Add(_Answer);
        }

        public Answer? GetById(int id)
        {
            foreach (Answer _Answer in answers)
            {
                if (_Answer.ID == id)
                {
                    return _Answer;
                }
            }
            return null;
        }
        public Answer this[int idx]
        {
            get
            {
               if(idx<0 || idx>=answers.Count)
               {
                    throw new IndexOutOfRangeException();
               }
                return answers[idx];
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var answer in answers)
            {
                sb.AppendLine(answer.ToString());
            }
            return sb.ToString();
        }
    }
}

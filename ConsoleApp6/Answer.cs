using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Answer : IComparable<Answer>
    {
        public int ID { get; }
        public string Text { get; }

        public Answer(int _ID,string _Text)
        {
            ID= _ID;
            Text= _Text;
        }

        public int CompareTo(Answer? other)
        {
            if(other==null)
            {
                return 1;
            }
            return ID.CompareTo(other.ID);
        }

        public override string ToString()
        {
            return $"{ID}/{Text}";
        }

        public override bool Equals(object? obj)
        {
            if(obj is Answer other && other !=null)
            {
                return ID==other.ID && Text==other.Text;
            }
            else
            {
                return false;
            }
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(ID,Text);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class QuestionList : List<Question>
    {
        private string fileName;

        public QuestionList(string _fileName)
        {
            this.fileName = _fileName;
        }
        public new void Add(Question question)
        {
            base.Add(question);
            using (StreamWriter sw = new StreamWriter(fileName, append: true))
            {
                sw.WriteLine("----- New Question -----");
                sw.WriteLine(question.ToString());
                sw.WriteLine();
            }
        }
    }
}

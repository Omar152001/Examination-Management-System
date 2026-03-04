using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class AnswerFile:List<AnswerList>
    {
        private string fileName;

        public AnswerFile(string _fileName)
        {
            this.fileName = _fileName;
        }
        public new void Add(AnswerList answerList)
        {
            base.Add(answerList);
            using (StreamWriter sw = new StreamWriter(fileName, append: true))
            {
                sw.WriteLine("----- New Answer -----");
                sw.WriteLine(answerList.ToString());
                sw.WriteLine();
            }
        }

    }
}

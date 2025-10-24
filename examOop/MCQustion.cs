using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examOop
{
    internal class MCQustion : Question
    {
        public MCQustion(string header,string body,double mark, Answer[] AnswerList):base(header,body,mark)
        {
            this.AnswerList = AnswerList;
        }
        public override void FormatQuestion()
        {
            Console.WriteLine($"{header} ,  {body}");
            foreach(var answer in AnswerList)
            {
                Console.WriteLine($"{answer.AnswerId} : {answer.AnswerText}");
            }
          
        }
    }
}

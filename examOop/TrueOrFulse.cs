using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examOop
{
    public class TrueOrFulse : Question
    {
        public TrueOrFulse(string header, string body, double mark) : base(header, body, mark)
        {
            AnswerList = new Answer[] {
            new Answer(1, "true"),
            new Answer(2, "false")
        };
        }
        public override void FormatQuestion()
        {
            Console.WriteLine($"{header} {body}");
            foreach(var answers in AnswerList)
            {
                Console.WriteLine($"{answers.AnswerId} : {answers.AnswerText} ");
            }
        }
    }
}

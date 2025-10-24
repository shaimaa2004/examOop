using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace examOop
{
    public abstract class Question
    {
        public string header { get; set; }
        public string body { get; set; }
        public double mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }
       public Question(string header,string body,double mark)
        {
            this.header = header;
            this.body = body;
            this.mark = mark;
        }
        public abstract void FormatQuestion();

    }
}

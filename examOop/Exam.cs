using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examOop
{
    public abstract class Exam
    { public int TimOfExam { get; set; }
        public int NumeOfQustion{ get; set; }
        public Question[]Questions { get; set; }
        public Exam(int TimOfExam, int NumeOfQustion)
        {
            this.TimOfExam = TimOfExam;
            this.NumeOfQustion = NumeOfQustion;
        }
        public abstract void FormatExam();
        public override string ToString()
        {
            return $"exam time : {TimOfExam} m ,Qustion :{NumeOfQustion}";
        }

      
    }
}

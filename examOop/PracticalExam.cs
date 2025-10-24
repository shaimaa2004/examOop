using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examOop
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int TimOfExam, int NumeOfQustion) : base(TimOfExam, NumeOfQustion) { }

        public override void FormatExam()
        {
            Console.WriteLine("Practical Exam");
            foreach(var exam in Questions)
            {
                int answe = int.Parse(Console.ReadLine());
                Console.WriteLine($"correct answer:{exam.RightAnswer.AnswerText}");
            }
        }
    }
}

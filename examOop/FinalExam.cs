using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examOop
{
    public class FinalExam :Exam
    {
        public FinalExam(int  TimOfExam ,int NumeOfQustion) : base(TimOfExam, NumeOfQustion) { }

        public override void FormatExam()
        {
            Console.WriteLine("Final Exam");
            double total = 0, tureanswe = 0;
            foreach (var que in Questions)
            {
                que.FormatQuestion();
                Console.WriteLine("your answer is:");
                if (int.TryParse(Console.ReadLine(), out int anser))
                {
                    if (que.RightAnswer != null && que.RightAnswer.AnswerId == anser)
                        tureanswe += que.mark;
                    total += que.mark;
                }
                else
                {
                    Console.WriteLine("invalid input");
                }
              
            }
                    Console.WriteLine($"your total grade :{tureanswe }/{ total}");
            
        }
    }
}

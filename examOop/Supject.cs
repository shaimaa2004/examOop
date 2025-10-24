using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examOop
{
    public class Supject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam exam { get; set; }
        public Supject(int SubjectId,string SubjectName)
        {
            this.SubjectId = SubjectId;
            this.SubjectName = SubjectName;
        }
        public void CreatExam(Exam exam)
        {
            this.exam = exam;
        }
        public override string ToString()
        {
            return $"subject:{SubjectName} , id ={SubjectId}";
        }
    }
}

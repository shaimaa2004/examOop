namespace examOop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Supject sup = new Supject(1, "oop");
            FinalExam final = new FinalExam(30, 2);

            TrueOrFulse trfu = new TrueOrFulse("Q1", "is encapsulation mennig data hiding", 10);
            trfu.RightAnswer = trfu.AnswerList[0];
            MCQustion mC = new MCQustion("Q2", "which of the these allows data hiding in oop",10,
            new Answer[]
            {
                new Answer(1,"encapsulation"),
                new Answer(2,"inhertance"),
                new Answer(3,"polymorphism")
            });
            mC.RightAnswer = mC.AnswerList[0];
            final.Questions = new Question[]
            {
                trfu,mC
            };
            sup.CreatExam(final);
            sup.exam.FormatExam();
             

        }
    }
}

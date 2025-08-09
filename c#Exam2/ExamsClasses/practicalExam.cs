using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam2.ExamsClasses
{
    public class practicalExam : Exam
    {
        public practicalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void displayExam()
        {
            foreach (var q in questions)
            {
                q.displayQuestion();
                Console.WriteLine("your answer");
                int ansId = int.Parse(Console.ReadLine());
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam2.ExamsClasses
{
    public class FinalExameL : Exam
    {
        public FinalExameL(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void displayExam()
        {
            int totalMarks = 0;
            int obtainedMarks = 0;
            foreach(var q in questions)
            {
              q.displayQuestion();
                int ansId = int.Parse(Console.ReadLine());
                totalMarks += q.marks;
                if (q.rightAnswer.answarid==ansId)
                {
                    obtainedMarks += q.marks;
                }

            }
            Console.WriteLine($"Total Marks: {totalMarks}, Obtained Marks: {obtainedMarks}");

        }


    }
}

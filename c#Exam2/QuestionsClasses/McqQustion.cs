using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam2.QuestionsClasses
{
    public class McqQustion : Question
    {
        public McqQustion(string header, string body, int marks) : base(header, body, marks)
        {

        }

        public override void displayQuestion()
        {
            Console.WriteLine($"{header}\n{body}(mark{marks})");
            foreach (var ans in answerslist)
            {
                Console.WriteLine(ans);
            }
        }
    }
}

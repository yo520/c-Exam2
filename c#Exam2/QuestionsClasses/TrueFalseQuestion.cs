using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam2.QuestionsClasses
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int marks) : base(header, body, marks)
        {
            answerslist.Add(new answers(1, "True"));
            answerslist.Add(new answers(2, "False"));
        }

        public override void displayQuestion()
        {
            Console.WriteLine($"{header}\n{body} (Mark: {marks})");
            foreach (var ans in answerslist)
                Console.WriteLine(ans);

        }
    }
}

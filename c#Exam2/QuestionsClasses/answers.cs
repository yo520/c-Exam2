using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam2.QuestionsClasses
{
    public class answers
    {
        public int answarid { get; set; }
        public string answertext { get; set; }

        public answers(int id,string text)
        {
            answarid = id;
            answertext = text;
        }
        public override string ToString()
        {
            return $"{answarid} - {answertext}";
        }

    }
}

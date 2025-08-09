using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using c_Exam2.classes;

namespace c_Exam2.ExamsClasses
{
    public abstract class Exam
    {
        public int time { get; set; }
        public int numberOfQuestions { get; set; }
        public List<Question> questions { get; set; }
        public Exam(int time, int numberOfQuestions)
        {
            this.time = time;
            this.numberOfQuestions = numberOfQuestions;
            questions = new List<Question>();
        }
        public abstract void displayExam();
    }
}

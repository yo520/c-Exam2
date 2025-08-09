using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_Exam2.QuestionsClasses
{
    public abstract class Question :ICloneable, IComparable<Question>
    {
        public string header { get; set; }
        public string body { get; set; }
        public int marks { get; set; }
        public List<answers> answerslist { get; set; }
        public answers rightAnswer { get; set; }

        public Question(string header, string body, int marks)
        {
            this.header = header;
            this.body = body;
            this.marks = marks;
           answerslist = new List<answers>();
        }
        public abstract void displayQuestion();
        public object Clone()
        {
            var cloned = (Question)this.MemberwiseClone();
            cloned.answerslist = new List<answers>(answerslist);
            return cloned;
        }

        public int CompareTo(Question? other)
        {
            return this.marks.CompareTo(other.marks);
        }

        public override string ToString()
        {
            return $"{header} - {body} - {marks} marks";
        }
    }
}

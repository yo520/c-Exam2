using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using c_Exam2.ExamsClasses;

namespace c_Exam2.subjectClass
{
    public class subject
    {
        public int subjectId { get; set; }
        public string subjectName { get; set; }
        public Exam exam { get; set; }
        public subject(int id, string name)
        {
            this.subjectId = id;
            this.subjectName = name;
            
        }
        public void createExam(Exam exam)
        {
            this.exam = exam;
        }
    }
}

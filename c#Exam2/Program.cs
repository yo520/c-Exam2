using c_Exam2.ExamsClasses;
using c_Exam2.QuestionsClasses;

namespace c_Exam2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            subjectClass.subject subject1 = new subjectClass.subject(1, "Mathematics");
            Exam exam1 = new FinalExameL(60, 2);
            Question question1 = new TrueFalseQuestion("Q1", "is 1+1=2?", 5); 
            question1.rightAnswer = question1.answerslist[0];
            Question question2 = new McqQustion("Q2", "what is my name", 20);
            question2.answerslist.Add(new answers(1, "youssif"));
            question2.answerslist.Add(new answers(2, "3amk"));
            question2.answerslist.Add(new answers(3, "the goat"));
            question2.rightAnswer = question2.answerslist[2];
            exam1.questions.Add(question1);  
            exam1.questions.Add(question2);
            subject1.createExam(exam1);
            subject1.exam.displayExam();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp6
{
    public class FinalExam:Exam
    {
        private List<Question> questions = new List<Question>();
        public List<Question> LQuestions
        {
            get { return questions; }
        }

        public FinalExam()
        {
            Exam exam = new Exam();
            exam.Time = DateTime.Now;
            exam.NumberOfQuestions = LQuestions.Count();
            foreach (Question q in LQuestions)
            {
                exam.AddQuestion(q);
            }
        }

        public FinalExam(DateTime time, int numQuestions, Subject subject)
        {
            this.Time = time;
            this.NumberOfQuestions = numQuestions;
        }

        public void AddMCQQuestion(MCQQuestion question)
        {
            questions.Add(question);
            AddQuestion(question);
            NumberOfQuestions = Questions.Count;
        }

        public void AddTFQuestion(TrueFalseQuestion question)
        {
            questions.Add(question);
            AddQuestion(question);
            NumberOfQuestions = Questions.Count;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}

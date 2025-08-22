using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp6
{
    public class PracticalExam: Exam
    {
        private List<MCQQuestion> mcqQuestions = new List<MCQQuestion>();
        public List<MCQQuestion> MCQQuestions
        {
            get { return mcqQuestions; }
        }

        public PracticalExam()
        {
            Exam exam = new Exam();
            exam.Time = DateTime.Now;
            exam.NumberOfQuestions = mcqQuestions.Count();
            foreach (MCQQuestion q in mcqQuestions)
            {
                exam.AddQuestion(q);
            }
        }

        public PracticalExam(DateTime time, int numQuestions, Subject subject)
        {
            this.Time = time;
            this.NumberOfQuestions = numQuestions;
        }

        public void AddMCQQuestion(MCQQuestion question)
        {
            mcqQuestions.Add(question);
            AddQuestion(question);
            NumberOfQuestions = Questions.Count;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}

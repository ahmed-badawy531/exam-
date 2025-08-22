using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class Exam
    {
        public DateTime Time { get; set; }
        public int NumberOfQuestions { get; set; }
        private List<Question> questions = new List<Question>();
        public List<Question> Questions
        {
            get { return questions; }
        }

        public void AddQuestion(Question question)
        {
            questions.Add(question);
        }

        public override string ToString()
        {
            return $"Exam Time: {Time}, Number of Questions: {NumberOfQuestions},Type: {GetType().Name}\n-------------------\nQuestions: [{string.Join("\n, ", questions.Select(x => x.ToString()))}]";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class MCQQuestion: Question
    {
        private List<Answer> answers = new List<Answer>();
        public List<Answer> Answers
        {
            get { return answers; }
        }
        public Answer RightAnswer { get; set; }

        public MCQQuestion(string header, string body, List<Answer> answers, Answer RightAnswer, int mark) : base(header, body, mark)
        {
            this.answers = answers;
            this.RightAnswer = RightAnswer;
        }

        public void AddAnswer(Answer answer)
        {
            answers.Add(answer);
        }

        public void AddAnswercorect(Answer answer)
        {
            answers.Add(answer);
        }
        public override string ToString()
        {
            return base.ToString() + $"\nAnswers: [{string.Join(", ", answers.Select(x => x.ToString()))}]\nRight Answer: {RightAnswer}";
        }
    }
}

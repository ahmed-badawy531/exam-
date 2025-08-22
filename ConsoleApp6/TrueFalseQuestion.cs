using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class TrueFalseQuestion: Question
    {
        public Answer[] Answers { get; }
        public Answer RightAnswer { get; set; }

        public TrueFalseQuestion(string header, string body, Answer RightAnswer, int mark) : base(header, body, mark)
        {
            Answers = new Answer[]
            {
            new Answer(1, "True"),
            new Answer(2, "False")
            };
            this.RightAnswer = RightAnswer;
        }

        public override string ToString()
        {
            return base.ToString() + $", Answers: [{string.Join(", ", Answers.Select(x => x.ToString()))}], Right Answer: {RightAnswer}";
        }
    }
}

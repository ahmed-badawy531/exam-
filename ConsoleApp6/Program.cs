using System;
using System.Collections.Generic;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject Science = new Subject(1, "Science");
            Science.CreateExam(ExamTypes.Final, DateTime.Now.AddDays(2), 3);
            TrueFalseQuestion q1 = new TrueFalseQuestion("True Or False 01", "Calcium is an element and not a compound", new Answer(1, "True"), 3);
            Science.Exam.AddQuestion(q1);
            TrueFalseQuestion q2 = new TrueFalseQuestion("True Or False 02", "H2O is the checmical name for Hydrocloric Acid", new Answer(3, "False"), 2);
            Science.Exam.AddQuestion(q2);

            MCQQuestion q3 = new MCQQuestion("MCQ 01", "The checmical symbo for Oxygen is ...", new List<Answer>
        {
            new Answer(1, "FE2"),
            new Answer(2, "O2"),
            new Answer(3, "CO2"),
            new Answer(4, "O3")
        },
            new Answer(2, "O2"),
            5);
            Science.Exam.AddQuestion(q3);

            Console.WriteLine(Science.Exam);
        }
    }
}

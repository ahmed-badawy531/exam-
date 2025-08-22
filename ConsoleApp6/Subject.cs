using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class Subject : Exam
    {
        public int Id { get; }
        public string Name { get; set; }
        public Exam Exam { get; set; }

        public Subject(int id, string name)
        {
            Id = id;
            Name = name;
            Exam = null;
        }

        public void CreateExam(ExamTypes type, DateTime time, int numberOfQuestions)
        {
            Exam = type switch
            {
                ExamTypes.Final => new FinalExam(time, numberOfQuestions, this),
                ExamTypes.Practical => new PracticalExam(time, numberOfQuestions, this),
                _ => throw new NotImplementedException()
            };
        }
        public override string ToString()
        {
            return $"Subject Id: {Id}, Name: {Name}\n" +
                   (Exam != null ? Exam.ToString() : "No exam assigned.");
        }
    }
}

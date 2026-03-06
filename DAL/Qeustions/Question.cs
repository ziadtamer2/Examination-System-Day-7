using DAL.Answer_Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Qeustions
{
    /*
     •	string Header
    •	string Body
    •	int Marks
    •	AnswerList Answers
    •	Answer CorrectAnswer
    Methods:
    •	abstract void Display();
    •	abstract bool CheckAnswer(Answer studentAnswer);
    •	Override:
    o	ToString()
    o	Equals()

     */
    public abstract class Question
    {
        #region Prop
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList Answers { get; set; }
        public AnswerList CorrectAnswerList { get; set; }
        #endregion
        protected Question(string header, string body, int marks)
        {
            if (string.IsNullOrWhiteSpace(header)) throw new ArgumentException("Header cannot be empty.");
            if (string.IsNullOrWhiteSpace(body)) throw new ArgumentException("Body cannot be empty.");
            if (marks <= 0) throw new ArgumentException("Marks must be > 0.");

            Header = header;
            Body = body;
            Marks = marks;
            Answers = new AnswerList();
            CorrectAnswerList = new AnswerList();
        }
        #region Method

        public virtual void Display()
        {
            Console.WriteLine(Header);
            Console.WriteLine(Body);
            Console.WriteLine("Answers:");

            for (int i = 0; i < Answers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Answers[i].Text}");
            }
        }

        public abstract bool CheckAnswer(AnswerList studentAnswer);

        public override string ToString()
        => $"[{GetType().Name}] {Header}\n{Body}\nMarks: {Marks}";


        public override bool Equals(object? obj)
        {
            return obj is Question other &&
                   Header == other.Header &&
                   Body == other.Body &&
                   Marks == other.Marks;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Header, Body);
        }
        #endregion
    }
}

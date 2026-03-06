using DAL.Answer_Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Qeustions
{
    public class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string header, string body, int marks) : base(header, body, marks) { }

        public override void Display()
        {
            Console.WriteLine($"\n{Header}");
            Console.WriteLine($"  {Body}");
            for (int i = 0; i < Answers.Count; i++)
                Console.WriteLine($"\t{Answers[i]}");
        }

        public override bool CheckAnswer(AnswerList studentAnswers)
        {
            if (studentAnswers == null || studentAnswers.Count == 0) return false;
            return studentAnswers[0].Equals(CorrectAnswerList[0]);
        }


    }
}

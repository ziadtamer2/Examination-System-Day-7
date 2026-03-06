using DAL.Answer_Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Qeustions
{
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(string header, string body, int marks) : base(header, body, marks) { }

        public override void Display()
        {
            Console.WriteLine($"\n{Header}");
            Console.WriteLine($"  {Body}  (Select ALL that apply)");
            for (int i = 0; i < Answers.Count; i++)
                Console.WriteLine($"\t{Answers[i]}");
        }

        public override bool CheckAnswer(AnswerList studentAnswers)
        {
            if (studentAnswers == null) 
                return false;
            if (studentAnswers.Count != CorrectAnswerList.Count)
                return false;

            for (int i = 0; i < CorrectAnswerList.Count; i++)
            {
                bool found = false;
                for (int j = 0; j < studentAnswers.Count; j++)
                    if (studentAnswers[j].Equals(CorrectAnswerList[i])) 
                    {
                        found = true;
                        break; 
                    }
                if (!found)
                    return false;
            }
            return true;
        }


    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Exam_Model
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions, Subject subject)
            : base(time, numberOfQuestions, subject) { }

        public override void ShowExam()
        {
            Console.WriteLine($"\n Final Exam — {Subject.Name}");
            Console.WriteLine($"\t Time: {Time} minutes || Questions: {NumberOfQuestions}");
        }

        public override void Finish()
        {
            base.Finish();

            Console.WriteLine("\n Your Submitted Answers:");
            foreach (var kvp in _questionAnswers)
            {
                Console.WriteLine($"\n  Q: {kvp.Key.Body}");
                Console.Write("  Your answers: ");
                for (int i = 0; i < kvp.Value.Count; i++)
                    Console.Write(kvp.Value[i] + " ");
                Console.WriteLine();
            }

            Console.WriteLine("\n  Results will be announced later.");

            var sb = new StringBuilder();
            sb.AppendLine("=============================================");
            sb.AppendLine("  Final Exam Submission  —  CONFIDENTIAL");
            sb.AppendLine($"  Subject : {Subject.Name}");
            sb.AppendLine($"  Date    : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("=============================================");
            sb.AppendLine();

            foreach (var kvp in _questionAnswers)
            {
                sb.AppendLine($"Q: {kvp.Key.Body}");

                sb.Append("  Student answer(s) : ");
                for (int i = 0; i < kvp.Value.Count; i++) sb.Append(kvp.Value[i] + " ");
                sb.AppendLine();

                sb.AppendLine("  Correct answer(s) : [hidden — Final Exam]");
                sb.AppendLine();
            }

            sb.AppendLine("  Score: To be released by the instructor.");
            sb.AppendLine("=============================================");

            saveFinishedExam(sb.ToString(), @"E:\SuperTryHard\C#\Day 7\Lab\Day 7 Sol\DAL");
        }

        public override object Clone()
        {
            var copy = new FinalExam(Time, NumberOfQuestions, Subject);
            foreach (var q in _questions)
                copy.AddQuestion(q);
            return copy;
        }
    }
}

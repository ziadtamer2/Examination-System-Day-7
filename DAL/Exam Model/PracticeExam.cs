using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Exam_Model
{
    public class PracticeExam : Exam
    {
        public PracticeExam(int time, int numberOfQuestions, Subject subject)
            : base(time, numberOfQuestions, subject) { }

        public override void ShowExam()
        {
            Console.WriteLine($"\n Practice Exam — {Subject.Name}");
            Console.WriteLine($"\t Time: {Time} minutes | Questions: {NumberOfQuestions}");
        }

        public override void Finish()
        {
            base.Finish();

            Console.WriteLine("\n Review:");
            foreach (var kvp in _questionAnswers)
            {
                var q = kvp.Key;
                Console.WriteLine($"\n  Q: {q.Body}");

                Console.Write("  Your answers:    ");
                for (int i = 0; i < kvp.Value.Count; i++) Console.Write(kvp.Value[i] + " ");

                Console.Write("\n  Correct answers: ");
                for (int i = 0; i < q.CorrectAnswerList.Count; i++) Console.Write(q.CorrectAnswerList[i] + " ");

                bool correct = q.CheckAnswer(kvp.Value);
                Console.WriteLine(correct ? "\n Correct" : "\n Incorrect.");
            }

            CorrectExam();

            var sb = new StringBuilder();
            sb.AppendLine("=============================================");
            sb.AppendLine("  Practice Exam Results");
            sb.AppendLine($"  Subject : {Subject.Name}");
            sb.AppendLine($"  Date    : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("=============================================");
            sb.AppendLine();

            int totalMarks = 0;
            int earnedMarks = 0;

            foreach (var kvp in _questionAnswers)
            {
                var q = kvp.Key;
                var student = kvp.Value;
                bool correct = q.CheckAnswer(student);

                totalMarks += q.Marks;
                if (correct) earnedMarks += q.Marks;

                sb.AppendLine($"Q: {q.Body}");

                sb.Append("  Your answer(s)    : ");
                for (int i = 0; i < student.Count; i++) sb.Append(student[i] + " ");
                sb.AppendLine();

                sb.Append("  Correct answer(s) : ");
                for (int i = 0; i < q.CorrectAnswerList.Count; i++) sb.Append(q.CorrectAnswerList[i] + " ");
                sb.AppendLine();

                sb.AppendLine($"  Result \t: {(correct ? "Correct" : "Wrong")} ({q.Marks} marks)");
                sb.AppendLine();
            }

            sb.AppendLine("=============================================");
            sb.AppendLine($"  Final Score : {earnedMarks} / {totalMarks}");
            sb.AppendLine($"  Percentage  : {(totalMarks > 0 ? earnedMarks * 100.0 / totalMarks : 0):F1}%");
            sb.AppendLine("=============================================");

            saveFinishedExam(sb.ToString(), @"E:\SuperTryHard\C#\Day 7\Lab\Day 7 Sol\DAL");
        }

        public override object Clone()
        {
            var copy = new PracticeExam(Time, NumberOfQuestions, Subject);
            foreach (var q in _questions)
                copy.AddQuestion(q);
            return copy;
        }
    }
}

using DAL;
using DAL.Answer_Model;
using DAL.Exam_Model;
using DAL.Exam_Model.Interfaces;
using DAL.Qeustions;

namespace Day_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            var subject = new Subject("C# Programming");

          
            Console.WriteLine("── Enrolling Students ──────────────────────");
            var s1 = new Student("Dawood", 1);
            var s2 = new Student("Abutalib", 2);
            var s3 = new Student("Omar", 3);
            subject.Enroll(s1);
            subject.Enroll(s2);
            subject.Enroll(s3);

            var practiceQList = new QuestionList("practice_questions.log");
            var finalQList = new QuestionList("final_questions.log");

            var tfQ = new TrueFalseQuestion("Q1", "C# is an object-oriented language.", 2);
            tfQ.CorrectAnswerList.Add(new Answer(1, "True"));
            practiceQList.Add(tfQ);
            finalQList.Add(tfQ);

            var coQ = new ChooseOneQuestion("Q2", "Which keyword defines an abstract class?", 3);
            coQ.Answers.Add(new Answer(1, "interface"));
            coQ.Answers.Add(new Answer(2, "abstract"));
            coQ.Answers.Add(new Answer(3, "virtual"));
            coQ.Answers.Add(new Answer(4, "sealed"));
            coQ.CorrectAnswerList.Add(new Answer(2, "abstract"));
            practiceQList.Add(coQ);
            finalQList.Add(coQ);

            var caQ = new ChooseAllQuestion("Q3", "Which are value types in C#?", 4);
            caQ.Answers.Add(new Answer(1, "int"));
            caQ.Answers.Add(new Answer(2, "string"));
            caQ.Answers.Add(new Answer(3, "struct"));
            caQ.Answers.Add(new Answer(4, "class"));
            caQ.CorrectAnswerList.Add(new Answer(1, "int"));
            caQ.CorrectAnswerList.Add(new Answer(3, "struct"));
            practiceQList.Add(caQ);
            finalQList.Add(caQ);

            
            var practiceExam = new PracticeExam(1, practiceQList.Count, subject);
            var finalExam = new FinalExam(60, finalQList.Count, subject);

            foreach (var q in practiceQList) practiceExam.AddQuestion(q);
            foreach (var q in finalQList) finalExam.AddQuestion(q);

            var examRepo = new Repository<Exam>();
            examRepo.Add(practiceExam);
            examRepo.Add(finalExam);
            examRepo.Sort();

            Console.WriteLine("\n── Select Exam Type ────────────────────────");
            Console.WriteLine("  1 - Practice Exam");
            Console.WriteLine("  2 - Final Exam");
            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            IExamBehaviour selectedExam = choice?.Trim() == "2" ? finalExam : practiceExam;

            Console.WriteLine($"\nYou selected: {selectedExam.GetType().Name}");

            try
            {
                selectedExam.Start();
                selectedExam.Finish();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            Console.WriteLine("\n Question logs saved to:");
            Console.WriteLine("\t practice_questions.log");
            Console.WriteLine("\t final_questions.log");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

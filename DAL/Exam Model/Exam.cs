using DAL.Answer_Model;
using DAL.Event_Model;
using DAL.Exam_Model.Interfaces;
using DAL.Qeustions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DAL.Exam_Model
{
    /*
     •	int Time
    •	int NumberOfQuestions
    •	Question[] Questions
    •	Dictionary<Question, Answer> QuestionAnswerDictionary
    •	Subject Subject
    •	ExamMode Mode
    Methods:
    •	abstract void ShowExam();
    •	virtual void Start();
    •	virtual void Finish();
    •	CorrectExam()
    •	Override:
    o	ToString()
    o	Equals()
    o	GetHashCode()

     */
    public abstract class Exam : ICloneable, IComparable<Exam>, IExamBehaviour
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Subject Subject { get; set; }
        public ExamMode Mode { get; protected set; }

        protected readonly List<Question> _questions = new List<Question>();
        protected readonly Dictionary<Question, AnswerList> _questionAnswers = new Dictionary<Question, AnswerList>();

        public event ExamStartedHandler ExamStarted;

        protected Exam(int time, int numberOfQuestions, Subject subject)
        {
            if (time <= 0)
                throw new ArgumentException("Time must be > 0.");
            if (numberOfQuestions <= 0)
                throw new ArgumentException("Number of questions must be > 0.");
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Subject = subject ?? throw new ArgumentNullException(nameof(subject));
            Mode = ExamMode.Queued;
        }

        public void AddQuestion(Question q)
        {
            if (q == null)
                throw new ArgumentNullException(nameof(q));
            _questions.Add(q);
        }

        public abstract void ShowExam();

        public virtual void Start()
        {
            Mode = ExamMode.Starting;
            Console.WriteLine($"\n Exam is Starting — notifying students of {Subject.Name}...");
            Subject.NotifyStudents(this);
            ExamStarted?.Invoke(this, new ExamEventArgs(Subject, this));

            Console.WriteLine("\n Exam Started ");
            ShowExam();

            Console.WriteLine("\n Answer the questions ");

            // ── Bonus: Stopwatch timer ───────────────────────────────────────
            var stopWatch = Stopwatch.StartNew();
            var duration = TimeSpan.FromMinutes(Time);

            foreach (var q in _questions)
            {
                if (stopWatch.Elapsed > duration)
                {
                    Console.WriteLine("=============================================");
                    Console.WriteLine("============= Time Out ======================");
                    Console.WriteLine("=============================================");
                    break;
                }

                q.Display();
                Console.Write("  Your answer (enter ID, comma-separated for multiple): ");
                string input = Console.ReadLine() ?? "";

                var studentAnswers = new AnswerList();
                foreach (var part in input.Split(','))
                {
                    if (int.TryParse(part.Trim(), out int id))
                    {
                        var ans = q.Answers.GetById(id);
                        if (ans != null) studentAnswers.Add(ans);
                    }
                }
                _questionAnswers[q] = studentAnswers;
            }

            stopWatch.Stop();
        }

        public virtual void Finish()
        {
            Mode = ExamMode.Finished;
            Console.WriteLine("\n Exam Finished ");
        }

        public void CorrectExam()
        {
            int totalMarks = 0;
            int earnedMarks = 0;

            foreach (var kvp in _questionAnswers)
            {
                var q = kvp.Key;
                totalMarks += q.Marks;
                if (q.CheckAnswer(kvp.Value))
                    earnedMarks += q.Marks;
            }

            Console.WriteLine($"\n Result: {earnedMarks} / {totalMarks}");
        }

        protected void saveFinishedExam(string content, string folderPath)
        {
            string fileName = GetType().Name + Guid.NewGuid().ToString() + ".txt";
            string path = Path.Combine(folderPath, fileName);

            using StreamWriter writer = new StreamWriter(path, true);
            writer.WriteLine(content);

            Console.WriteLine($"\n Results saved to: {path}");
        }

        public int CompareTo(Exam other)
        {
            if (other == null) return 1;
            int cmp = Time.CompareTo(other.Time);
            return cmp != 0 ? cmp : NumberOfQuestions.CompareTo(other.NumberOfQuestions);
        }

        public override string ToString()
            => $"[{GetType().Name}] Time={Time}m, Questions={NumberOfQuestions}, Mode={Mode}";
        public override bool Equals(object obj)
            => obj is Exam e && e.Time == Time && e.NumberOfQuestions == NumberOfQuestions && e.Subject.Name == Subject.Name;
        public override int GetHashCode()
            => HashCode.Combine(Time, NumberOfQuestions, Subject.Name);

        public abstract object Clone();
    }
}

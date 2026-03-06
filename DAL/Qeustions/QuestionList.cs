using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Qeustions
{
    public class QuestionList : List<Question>
    {
        private readonly string _logFile;

        public QuestionList(string logFileName)
        {
            if (string.IsNullOrWhiteSpace(logFileName)) throw new ArgumentException("Log file name required.");
            _logFile = logFileName;
        }

        public new void Add(Question question)
        {
            if (question == null)
                throw new ArgumentNullException(nameof(question));
            
            base.Add(question);

            
            using (var sw = new StreamWriter(_logFile, append: true))
            {
                sw.WriteLine($"[{DateTime.Now}] {question}");
                sw.WriteLine($"  Answers:");
                for (int i = 0; i < question.Answers.Count; i++)
                    sw.WriteLine($"\t {question.Answers[i]}");
                sw.WriteLine();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace DAL.Answer_Model
{
    /*
     •	Must publicly use an Answer[]
•	Provide:
o	Add(Answer answer)
o	GetById(int id)
o	Indexer
o	Count property

     */
    public class AnswerList
    {
        private readonly List<Answer> _answers = new List<Answer>();

        public int Count => _answers.Count;

        public void Add(Answer answer)
        {
            if (answer == null) throw new ArgumentNullException(nameof(answer));
            _answers.Add(answer);
        }

        public Answer GetById(int id) => _answers.Find(a => a.Id == id);

        public Answer this[int index] => _answers[index];

        public IReadOnlyList<Answer> All => _answers.AsReadOnly();

        public override string ToString()
        {
            var sb = new StringBuilder();
            foreach (var a in _answers)
                sb.AppendLine(a.ToString());
            return sb.ToString();
        }


    }
}

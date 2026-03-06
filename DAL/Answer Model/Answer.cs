using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Answer_Model
{
    /*
     Properties:
•	int Id
•	string Text
Override:
•	ToString()
•	Equals()
•	GetHashCode()
Implement:
•	IComparable<Answer>
o	Compare based on Id
 
     
     */
    public class Answer:IComparable<Answer>
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public Answer(int id, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) 
                throw new ArgumentException("Answer text cannot be empty.");
            Id = id;
            Text = text;
        }
        public override string ToString()
        => $" {Id}) {Text}";

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Text);
        }
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (obj is Answer answer)
            {
                return Id==answer.Id && Text==answer.Text;
            }
            return false;
        }

        public int CompareTo(Answer? other)
        {
            if (other is null) return 1; 
            return Id.CompareTo(other.Id);
        }
    }
}

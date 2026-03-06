using DAL.Event_Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Exam_Model
{
    /*
     Properties:
    •	string Name
    •	int Id
    Method:
    •	void OnExamStarted(object sender, ExamEventArgs e)

     */
    public class Student
    {
        public string Name { get; set; }
        public int Id { get; set; }

        public Student(string name, int id)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Student name required.");
            Name = name;
            Id = id;
        }

        public void OnExamStarted(object sender, ExamEventArgs e)
        {
            Console.WriteLine($" [{Name}] notified: Exam for '{e.Subject.Name}' is starting!");
        }

        public override string ToString() => $"Student({Id}, {Name})";
        public override bool Equals(object obj) => obj is Student s && s.Id == Id;
        public override int GetHashCode() => Id.GetHashCode();
    }
}

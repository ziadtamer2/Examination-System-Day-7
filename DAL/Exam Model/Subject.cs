using DAL.Event_Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Exam_Model
{
    /*
     Properties:
    •	string Name
    •	Student[] EnrolledStudents
    Methods:
    •	Enroll(Student student)
    •	NotifyStudents()

     */

    public class Subject
    {
        public string Name { get; set; }

        private readonly List<Student> _enrolledStudents = new List<Student>();
        public IReadOnlyList<Student> EnrolledStudents => _enrolledStudents.AsReadOnly();

        public event ExamStartedHandler ExamStarted;

        public Subject(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Subject name required.");
            Name = name;
        }

        public void Enroll(Student student)
        {
            if (student == null) 
                throw new ArgumentNullException(nameof(student));
            if (!_enrolledStudents.Contains(student))
            {
                _enrolledStudents.Add(student);
                ExamStarted += student.OnExamStarted;
                Console.WriteLine($" {student.Name} enrolled in {Name}.");
            }
        }

        public void NotifyStudents(Exam exam)
        {
            ExamStarted?.Invoke(this, new ExamEventArgs(this, exam));
        }

        public override string ToString() => $"Subject: {Name} ({_enrolledStudents.Count} students)";
    }
}

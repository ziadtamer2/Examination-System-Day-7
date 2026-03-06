using DAL.Exam_Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Event_Model
{
    public delegate void ExamStartedHandler(object sender, ExamEventArgs e);

    public class ExamEventArgs : EventArgs
    {
        public Subject Subject { get; }
        public Exam Exam { get; }

        public ExamEventArgs(Subject subject, Exam exam)
        {
            Subject = subject;
            Exam = exam;
        }
    }

}

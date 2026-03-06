using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Exam_Model.Interfaces
{
    public interface IExamBehaviour
    {
        void ShowExam();
        void Start();
        void Finish();
        void CorrectExam();
    }
}

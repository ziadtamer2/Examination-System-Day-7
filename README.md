# Examination Management System

A C# console app for managing exams — students enroll in a subject, get notified when an exam starts, answer questions under a timer, and their results are saved to a file.

---

## What This Project Does

- A **Subject** has students enrolled in it
- When an exam **starts**, all enrolled students get notified automatically
- Students answer questions one by one — there's a **countdown timer** running
- When the exam **ends**, results are shown and saved to a file
- **Practice exams** show you the correct answers and your score
- **Final exams** hide the correct answers and just say "results will be announced later"

---

## Project Structure

```
Day_7/
└── Program.cs

DAL/
├── Answer_Model/
│   ├── Answer.cs
│   └── AnswerList.cs
│
├── Qeustions/
│   ├── Question.cs
│   ├── TrueFalseQuestion.cs
│   ├── ChooseOneQuestion.cs
│   ├── ChooseAllQuestion.cs
│   └── QuestionList.cs
│
├── Exam_Model/
│   ├── ExamMode.cs
│   ├── IExamBehaviour.cs
│   ├── Exam.cs
│   ├── PracticeExam.cs
│   ├── FinalExam.cs
│   ├── Student.cs
│   └── Subject.cs
│
├── Event_Model/
│   └── ExamEventArgs.cs
│
└── Repositry.cs
```

---

## Classes at a Glance

**`Answer`** — a single answer option with an Id and Text.

**`AnswerList`** — a wrapper around a list of answers. Used everywhere answers are stored — question options, correct answers, and student responses.

**`Question`** — the base class for all question types. Holds the question text, marks, answer options, and correct answers. Has two subtypes:
- `TrueFalseQuestion` — auto-adds True/False options
- `ChooseOneQuestion` — pick one correct answer
- `ChooseAllQuestion` — pick all correct answers (order doesn't matter)

**`QuestionList`** — a list of questions that automatically logs every question added to a `.log` file.

**`Subject`** — represents a course. You enroll students into it, and it fires a notification to all of them when an exam starts.

**`Student`** — has a name and ID. When notified, prints a message to the console.

**`Exam`** — the core abstract class. Runs the exam, collects answers, grades them, and saves results to a file. Two concrete types:
- `PracticeExam` — shows correct answers and score after finishing
- `FinalExam` — hides correct answers, announces results later

**`Repository<T>`** — a generic container that can store, sort, and retrieve any type that supports cloning and comparison. Used to hold exams.

**`ExamMode`** — an enum with three states: `Queued`, `Starting`, `Finished`.

**`IExamBehaviour`** — an interface that defines what every exam must be able to do: `ShowExam`, `Start`, `Finish`, `CorrectExam`.

---

## What We Changed from the Spec

The assignment spec was followed closely, but a few things were adjusted to make the code work better:

**1. `CorrectAnswer` became `CorrectAnswerList`**
The spec had a single `Answer` for the correct answer. We changed it to an `AnswerList` because `ChooseAllQuestion` needs multiple correct answers.

**2. `CheckAnswer` takes an `AnswerList` instead of a single `Answer`**
Follows from the change above — we need to compare a list of student answers against a list of correct answers.

**3. The event moved from `Exam` to `Subject`**
The spec put `ExamStarted` on `Exam`. We moved it to `Subject` so that enrolling a student once is enough — they get notified for every exam on that subject automatically. No manual wiring needed per exam.

**4. `Clone()` is abstract on `Exam`**
This forces each subclass to define how it copies itself, which avoids accidental shallow copies.

**5. `Display()` is virtual, not abstract**
We added a default implementation in `Question` so subclasses only override it when they need something different.


---

## Bonus Features

### Timer
Every exam has a time limit. A `Stopwatch` starts before the first question. If time runs out mid-exam, it prints a "Time Out" message and stops accepting answers.

```
=============================================
============= Time Out ======================
=============================================
```

### Save Results to File
When an exam finishes, the results are written to a `.txt` file with a unique name (using a `Guid`). The file is saved to:
```
D:\iti\C#\Labs\Day06\ExaminationManagementSystem\Answers
```

- **Practice exam file** — includes your answers, the correct answers, and your final score
- **Final exam file** — includes only your answers, correct answers are hidden

### `IExamBehaviour` Interface
Defines the contract all exams must follow:

```csharp
public interface IExamBehaviour
{
    void ShowExam();
    void Start();
    void Finish();
    void CorrectExam();
}
```

This lets `Main` work with any exam type through the interface without knowing whether it's a Practice or Final exam.

---


## Sample Output

```
── Enrolling Students ──────────────────────
 Dawood enrolled in C# Programming.
 Abutalib enrolled in C# Programming.
 Omar enrolled in C# Programming.

── Select Exam Type ────────────────────────
  1 - Practice Exam
  2 - Final Exam
Enter choice: 1

 Exam is Starting — notifying students of C# Programming...
 [Dawood] notified: Exam for 'C# Programming' is starting!
 [Abutalib] notified: Exam for 'C# Programming' is starting!
 [Omar] notified: Exam for 'C# Programming' is starting!

 Practice Exam — C# Programming
     Time: 1 minutes | Questions: 3

Q1
  C# is an object-oriented language.
    [1] True
    [2] False

  Your answer (enter ID, comma-separated for multiple): 1

 Exam Finished

 Review:
  Q: C# is an object-oriented language.
  Your answers:    The Question Id is : 1 , and the answer is : True
  Correct answers: The Question Id is : 1 , and the answer is : True
 Correct

 Result: 2 / 2

 Results saved to: D:\...\Answers\PracticeExam3f2a1b....txt
```

---

## Output Files

| File | What's in it |
|---|---|
| `practice_questions.log` | Every question added to the practice list |
| `final_questions.log` | Every question added to the final list |
| `PracticeExam<guid>.txt` | Your answers, correct answers, and score |
| `FinalExam<guid>.txt` | Your answers only — correct answers hidden |

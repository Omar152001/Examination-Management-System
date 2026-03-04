# Exam System - Design Decisions

This is a C# console application that simulates an exam system. Let me walk you through why things are built the way they are.

## What Does This Do?

This is an exam management system where students can take different types of exams (practice or final) with various question types (multiple choice, true/false, choose all that apply). Think of it like a simple quiz app but in the console.

## Core Design Decisions

### 1. **Why Use Abstract Classes?**

Both `Question` and `Exam` are abstract classes. Here's why:

- **Question**: Different question types (true/false, choose-one, choose-all) behave differently. By making Question abstract, we force every question type to implement its own `display()` and `CheckAnswer()` methods. This means a True/False question can validate that only one answer is correct, while a Choose-All question can require multiple correct answers.

- **Exam**: Practice exams show you the correct answers after you finish (so you can learn), but final exams don't (because that would be cheating!). The abstract `ShowExam()` method lets each exam type decide what to display.

### 2. **Events & Delegates - The Notification System**

When an exam starts, all enrolled students need to be notified. Instead of the exam directly calling each student, we use C#'s event system:

```csharp
public delegate void ExamStartedHandler(object sender, ExamEventArgs e);
```

**Why this way?**
- **Loose coupling**: The exam doesn't need to know anything about students beyond "someone might care when I start"
- **Scalability**: Easy to add more listeners (like teachers, admins) without changing the Exam class
- **Real-world pattern**: This mirrors how real systems work - you subscribe to notifications

### 3. **Generic Repository**

The `Repository<T>` class can store any type that implements `ICloneable` and `IComparable<T>`:

```csharp
public class Repository<T> where T : ICloneable, IComparable<T>
```

**Why these constraints?**
- `ICloneable`: We might need to duplicate exams or create templates
- `IComparable<T>`: We want to sort items (like sorting exams by date or time)
- **Reusability**: One repository class can handle exams, questions, students, anything

### 4. **Separation of Concerns**

Each class has one clear job:
- `Question`: Knows how to display itself and check if an answer is correct
- `Exam`: Manages the exam lifecycle (start, finish, scoring)
- `Subject`: Manages enrolled students and associated exams
- `Student`: Represents a student and can respond to exam notifications
- `AnswerList` & `QuestionList`: Manage collections with file I/O

### 5. **File Logging**

Questions and answers are logged to text files (`questions_log.txt`, `answers_log.txt`). This is simple persistence without needing a database for a console app.

### 6. **Enum for Exam State**

`ExamMode` tracks whether an exam is Queued, Starting, InProgress, or Finished. Using an enum instead of strings prevents typos and makes the code clearer.

### 7. **Dictionary for Answer Storage**

```csharp
Dictionary<Question, AnswerList> QuestionAnswerDictionary
```

This maps each question to the student's answers. A dictionary makes it easy to look up "what did the student answer for this specific question?" when grading.

## Design Patterns Used

- **Template Method Pattern**: Abstract methods in `Exam` and `Question` that subclasses override
- **Observer Pattern**: Events for exam start notifications
- **Repository Pattern**: Generic data storage with common operations

## Quick Start

1. Run the program
2. Choose between Practice or Final exam
3. Answer the questions by entering answer IDs
4. See your score!

Practice exams show you the correct answers. Final exams don't. That's the main difference!

using System;
using System.Collections.Generic;

namespace ConsoleApp6
{
    class Program
    {
        static void Main(string[] args)
        {
            Subject geo = new Subject("geography");

            Student s1 = new Student("Omar", 1);
            Student s2 = new Student("Ali", 2);
            geo.Enroll(s1);
            geo.Enroll(s2);

            QuestionList questionList = new QuestionList("questions_log.txt");

            AnswerList q1Answers = new AnswerList();
            q1Answers.Add(new Answer(1, "Hankok"));
            q1Answers.Add(new Answer(2, "Rome"));
            q1Answers.Add(new Answer(3, "Egypt"));
            AnswerList q1Correct = new AnswerList();
            q1Correct.Add(new Answer(3, "Egypt"));
            Question q1 = new ChooseOneQuestion("Q1", "What is the Capital of Egypt?", 5, q1Answers, q1Correct);
            questionList.Add(q1);

            AnswerList q2Answers = new AnswerList();
            q2Answers.Add(new Answer(1, "True"));
            q2Answers.Add(new Answer(2, "False"));
            AnswerList q2Correct = new AnswerList();
            q2Correct.Add(new Answer(1, "True"));
            Question q2 = new TrueFalseQuestion("Q2", "Paris is the Capital of France?", 5, q2Answers, q2Correct);
            questionList.Add(q2);

            AnswerList q3Answers = new AnswerList();
            q3Answers.Add(new Answer(1, "Cairo"));
            q3Answers.Add(new Answer(2, "Giza"));
            q3Answers.Add(new Answer(3, "Qena"));
            AnswerList q3Correct = new AnswerList();
            q3Correct.Add(new Answer(1, "Cairo"));
            q3Correct.Add(new Answer(2, "Giza"));
            q3Correct.Add(new Answer(3, "Qena"));

            Question q3 = new ChooseAllQuestion("Q3", "Select cities in Egypt", 10, q3Answers, q3Correct);
            questionList.Add(q3);

            PracticeExam practiceExam = new PracticeExam(60, questionList, geo, ExamMode.Queued);
            FinalExam finalExam = new FinalExam(60, questionList, geo, ExamMode.Queued);

            Console.WriteLine("Select Exam Type:");
            Console.WriteLine("1 - Practice Exam");
            Console.WriteLine("2 - Final Exam");
            int choice = int.Parse(Console.ReadLine() ?? throw new NullReferenceException());
            Exam selectedExam = choice == 1 ? (Exam)practiceExam : (Exam)finalExam;

            selectedExam.Start();
            AnswerFile answerFile = new AnswerFile("answers_log.txt");

            foreach (var question in questionList)
            {
                Console.WriteLine("----------------------");
                question.display();

                AnswerList studentAnswers = new AnswerList();
                Console.WriteLine("Enter Answer IDs separated by space:");
                string? input = Console.ReadLine();
                if (input != null)
                {
                    List<string> parts = new List<string>(input.Split(' '));
                    foreach (var part in parts)
                    {
                        int ansId;
                        if (int.TryParse(part, out ansId))
                        {
                            for (int j = 0; j < question.Answers.Count; j++)
                            {
                                if (question.Answers[j].ID == ansId)
                                    studentAnswers.Add(question.Answers[j]);
                            }
                        }
                    }
                }
                selectedExam.QuestionAnswerDictionary.Add(question, studentAnswers);
                answerFile.Add(studentAnswers);
            }
            Console.WriteLine("----------------------------------------");

            selectedExam.ShowExam();
            selectedExam.Finish();

            Console.WriteLine("Exam Completed!");

            Console.WriteLine("==================================================");

            Repository<Exam> examRepo = new Repository<Exam>();

            examRepo.Add(practiceExam);
            examRepo.Add(finalExam);

            var allExams = examRepo.GetAll();
            foreach (var exam in allExams)
            {
                Console.WriteLine(exam);
            }
        }
    }
}
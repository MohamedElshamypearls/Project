using Project.Base;

namespace ExaminationSystem
{
    // Final Exam class
    public class FinalExam : Exam
    {
        private int[] userAnswers;
        private int totalScore;
        private int maxScore;


        public FinalExam(TimeSpan timeOfExam, int numberOfQuestions)
            : base(timeOfExam, numberOfQuestions)
        {
            userAnswers = new int[numberOfQuestions];
        }

        public override void ShowExam()
        {
            Console.WriteLine($"\n=== FINAL EXAM ===");
            Console.WriteLine($"Time Allowed: {TimeOfExam}");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
            Console.WriteLine("==================\n");

            totalScore = 0;
            maxScore = 0;

            for (int i = 0; i < Questions.Length; i++)
            {
                if (Questions[i] != null)
                {
                    Console.WriteLine($"Question {i + 1} (Mark: {Questions[i].Mark}):");
                    Questions[i].DisplayQuestion();

                    if (int.TryParse(Console.ReadLine(), out int answer))
                    {
                        userAnswers[i] = answer;
                        if (answer == Questions[i].RightAnswerId)
                        {
                            totalScore += Questions[i].Mark;
                        }
                    }
                    maxScore += Questions[i].Mark;
                }
            }

            ShowResults();
        }

        private void ShowResults()
        {
            Console.WriteLine("\n=== FINAL EXAM RESULTS ===");

            for (int i = 0; i < Questions.Length; i++)
            {
                if (Questions[i] != null)
                {
                    Console.WriteLine($"\nQuestion {i + 1}: {Questions[i].Body}");
                    Console.WriteLine("Answers:");
                    foreach (var answer in Questions[i].AnswerList)
                    {
                        string marker = answer.AnswerId == Questions[i].RightAnswerId ? " (Correct)" : "";
                        string userMarker = answer.AnswerId == userAnswers[i] ? " [Your Answer]" : "";
                        Console.WriteLine($"  {answer.ToString()}{marker}{userMarker}");
                    }
                }
            }

            Console.WriteLine($"\nFinal Grade: {totalScore}/{maxScore} ({(double)totalScore / maxScore * 100:F1}%)");
        }

        public override object Clone()
        {
            var cloned = new FinalExam(TimeOfExam, NumberOfQuestions);
            cloned.Questions = Questions?.Select(q => (Question)q.Clone()).ToArray();
            return cloned;
        }
    }


}
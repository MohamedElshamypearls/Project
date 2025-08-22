using Project.Base;

namespace ExaminationSystem
{
    // Practical Exam class
    public class PracticalExam : Exam
    {

        public PracticalExam(TimeSpan timeOfExam, int numberOfQuestions)
            : base(timeOfExam, numberOfQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine($"\n=== PRACTICAL EXAM ===");
            Console.WriteLine($"Time Allowed: {TimeOfExam}");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
            Console.WriteLine("=====================\n");

            for (int i = 0; i < Questions.Length; i++)
            {
                if (Questions[i] != null)
                {
                    Console.WriteLine($"Question {i + 1} (Mark: {Questions[i].Mark}):");
                    Questions[i].DisplayQuestion();

                    Console.ReadLine(); // Get user input (not evaluated in practical)

                    // Show correct answer immediately
                    var correctAnswer = Questions[i].AnswerList.FirstOrDefault(a => a.AnswerId == Questions[i].RightAnswerId);
                    Console.WriteLine($"Correct Answer: {correctAnswer?.ToString() ?? "N/A"}");
                    Console.WriteLine();
                }
            }

            Console.WriteLine("=== PRACTICAL EXAM COMPLETED ===");
        }

        public override object Clone()
        {
            var cloned = new PracticalExam(TimeOfExam, NumberOfQuestions);
            cloned.Questions = Questions?.Select(q => (Question)q.Clone()).ToArray();
            return cloned;
        }
    }


}
namespace Project.Base
{
    // Base Exam class
    public abstract class Exam : ICloneable
    {
        public TimeSpan TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }


        protected Exam(TimeSpan timeOfExam, int numberOfQuestions)
        {
            TimeOfExam = timeOfExam;
            NumberOfQuestions = numberOfQuestions;
            Questions = new Question[numberOfQuestions];
        }

        public abstract void ShowExam();
        public abstract object Clone();

        public override string ToString()
        {
            return $"Exam Duration: {TimeOfExam}, Number of Questions: {NumberOfQuestions}";
        }
    }


}
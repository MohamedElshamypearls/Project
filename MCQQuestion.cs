using Project.Base;

namespace ExaminationSystem
{
    // MCQ Question (for both Final and Practical exams)
    public class MCQQuestion : Question
    {

        public MCQQuestion(string header, string body, int mark)
            : base(header, body, mark) { }

        public MCQQuestion(string header, string body, int mark, Answer[] answerList, int rightAnswerId)
            : base(header, body, mark, answerList, rightAnswerId) { }

        public override object Clone()
        {
            var cloned = new MCQQuestion(Header, Body, Mark);
            cloned.AnswerList = AnswerList?.Select(a => (Answer)a.Clone()).ToArray();
            cloned.RightAnswerId = RightAnswerId;
            return cloned;
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n{Header}");
            Console.WriteLine($"{Body}");
            if (AnswerList != null)
            {
                foreach (var answer in AnswerList)
                {
                    Console.WriteLine(answer.ToString());
                }
            }
            Console.Write("Your Answer: ");
        }
    }


}
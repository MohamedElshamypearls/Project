using Project.Base;

namespace ExaminationSystem
{
    public class TrueFalseQuestion : Question
    {


        public TrueFalseQuestion(string header, string body, int mark, int rightAnswerId)
            : base(header, body, mark)
        {
            AnswerList = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
            RightAnswerId = rightAnswerId;
        }

        public override object Clone()
        {
            var cloned = new TrueFalseQuestion(Header, Body, Mark, RightAnswerId);
            cloned.AnswerList = AnswerList.Select(a => (Answer)a.Clone()).ToArray();
            return cloned;
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n{Header}");
            Console.WriteLine($"{Body}");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
            Console.Write("Your Answer: ");
        }
    }


}
using System;
using System.Collections.Generic;
using System.Linq;
using ExaminationSystem;

namespace Project.Base
{

    // Base Question class
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public int RightAnswerId { get; set; }


        protected Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        protected Question(string header, string body, int mark, Answer[] answerList, int rightAnswerId)
            : this(header, body, mark)
        {
            AnswerList = answerList;
            RightAnswerId = rightAnswerId;
        }

        public abstract object Clone();
        public abstract void DisplayQuestion();

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return Mark.CompareTo(other.Mark);
        }

        public override string ToString()
        {
            return $"Header: {Header}, Body: {Body}, Mark: {Mark}";
        }
    }


}
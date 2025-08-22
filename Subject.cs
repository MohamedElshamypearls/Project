using Project.Base;

namespace ExaminationSystem
{
    // Subject class
    public class Subject : ICloneable, IComparable<Subject>, ICreateExam
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam ExamOfSubject { get; set; }

        public Subject() { }

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }

        public Subject(int subjectId, string subjectName, Exam exam)
            : this(subjectId, subjectName)
        {
            ExamOfSubject = exam;
        }

        public void CreateExam()
        {
            Console.WriteLine($"\nCreating exam for subject: {SubjectName}");
            Console.WriteLine("Choose exam type:");
            Console.WriteLine("1. Final Exam");
            Console.WriteLine("2. Practical Exam");
            Console.Write("Your choice: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.Write("Enter exam duration (minutes): ");
                if (int.TryParse(Console.ReadLine(), out int duration))
                {
                    Console.Write("Enter number of questions: ");
                    if (int.TryParse(Console.ReadLine(), out int numQuestions))
                    {
                        var timeSpan = TimeSpan.FromMinutes(duration);

                        switch (choice)
                        {
                            case 1:
                                ExamOfSubject = new FinalExam(timeSpan, numQuestions);
                                CreateFinalExamQuestions();
                                break;
                            case 2:
                                ExamOfSubject = new PracticalExam(timeSpan, numQuestions);
                                CreatePracticalExamQuestions();
                                break;
                            default:
                                Console.WriteLine("Invalid choice!");
                                return;
                        }

                        Console.WriteLine("Exam created successfully!");
                    }
                    else
                    {
                        throw new InvalidDataException("Invalid input for number of questions.");
                    }
                }
                else
                {
                    throw new InvalidDataException("Invalid input for exam duration.");
                }
            }
            else
            {
                throw new InvalidDataException("Invalid input for exam type selection.");
            }
        }

        private void CreateFinalExamQuestions()
        {
            for (int i = 0; i < ExamOfSubject.NumberOfQuestions; i++)
            {
                Console.WriteLine($"\nCreating Question {i + 1}:");
                Console.WriteLine("Choose question type:");
                Console.WriteLine("1. True/False");
                Console.WriteLine("2. MCQ");
                Console.Write("Your choice: ");

                if (int.TryParse(Console.ReadLine(), out int qType))
                {
                    Console.Write("Enter question header: ");
                    string header = Console.ReadLine();

                    Console.Write("Enter question body: ");
                    string body = Console.ReadLine();

                    Console.Write("Enter question marks: ");
                    if (int.TryParse(Console.ReadLine(), out int marks))
                    {
                        switch (qType)
                        {
                            case 1:
                                Console.Write("Enter correct answer (1 for True, 2 for False): ");
                                if (int.TryParse(Console.ReadLine(), out int tfAnswer))
                                {
                                    if (tfAnswer ==1 | tfAnswer == 2)
                                    {
                                        ExamOfSubject.Questions[i] = new TrueFalseQuestion(header, body, marks, tfAnswer);

                                    }
                                }
                              
                                break;
                            case 2:
                                CreateMCQQuestion(i, header, body, marks);
                                break;

                             default:
                                    throw new InvalidDataException("Invalid question type selected.");
                        }
                    }
                }
            }
        }

        private void CreatePracticalExamQuestions()
        {
            for (int i = 0; i < ExamOfSubject.NumberOfQuestions; i++)
            {
                Console.WriteLine($"\nCreating MCQ Question {i + 1}:");
                Console.Write("Enter question header: ");
                string header = Console.ReadLine();

                Console.Write("Enter question body: ");
                string body = Console.ReadLine();

                Console.Write("Enter question marks: ");
                if (int.TryParse(Console.ReadLine(), out int marks))
                {
                    CreateMCQQuestion(i, header, body, marks);
                }
            }
        }

        private void CreateMCQQuestion(int index, string header, string body, int marks)
        {
            Console.Write("Enter number of choices: ");
            if (int.TryParse(Console.ReadLine(), out int numChoices))
            {
                var answers = new Answer[numChoices];
                for (int j = 0; j < numChoices; j++)
                {
                    Console.Write($"Enter choice {j + 1}: ");
                    string choiceText = Console.ReadLine();
                    answers[j] = new Answer(j + 1, choiceText);
                }

                Console.Write("Enter correct answer number: ");
                if (int.TryParse(Console.ReadLine(), out int correctAnswer))
                {
                    ExamOfSubject.Questions[index] = new MCQQuestion(header, body, marks, answers, correctAnswer);
                }
            }
        }

        public object Clone()
        {
            var cloned = new Subject(SubjectId, SubjectName);
            cloned.ExamOfSubject = (Exam)ExamOfSubject?.Clone();
            return cloned;
        }

        public int CompareTo(Subject other)
        {
            if (other == null) return 1;
            return SubjectId.CompareTo(other.SubjectId);
        }

        public override string ToString()
        {
            return $"Subject ID: {SubjectId}, Subject Name: {SubjectName}";
        }
    }


}
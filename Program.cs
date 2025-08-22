using ExaminationSystem;

namespace Project
{
    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("--------- EXAMINATION SYSTEM ---------");

                // Create a subject
                Subject subject = new Subject(1, "Computer Science");

                // Create an exam for the subject
                subject.CreateExam();

                // Take the exam
                if (subject.ExamOfSubject != null)
                {
                    Console.WriteLine("\nPress Enter to start the exam...");
                    Console.ReadLine();

                    subject.ExamOfSubject.ShowExam();
                }
                else
                {
                    Console.WriteLine("No exam was created for this subject.");
                }

                Console.ReadLine();
            }
            catch (Exception ex )
            {

                Console.WriteLine(ex.Message);

                Console.ReadKey();

            }


        }
    }
}

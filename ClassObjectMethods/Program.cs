namespace ClassObjectMethods
{
    public class Program
    {
        static void Main()
        {
            //-Task 1: Created a class called student with properties called name and course.
            Student student1 = new Student();
            student1.Name = "John";
            student1.Course = "compute  r science";
            student1.Age = 20;

            Student student2 = new Student();
            student2.Name = "Reshab";
            student2.Course = "Biology";
            student2.Age = 24;

            Student student3 = new Student();
            student3.Name = "Ravi";
            student3.Course = "business";
            student3.Age = 22;

            Student.StudentCount = 3;

            Console.WriteLine($"student 1: {student1.Name}, {student1.Course},{student1.Age} ");
            Console.WriteLine($"student 2:{student2.Name},{student2.Course},{student2.Age}");
            Console.WriteLine($"student 3:{student3.Name},{student3.Course},{student3.Age}");
            Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
            Console.WriteLine();


            // ---- Task 2: Created a class called calculator with methods called add and multiply.---- //
            Calculator calculator = new Calculator();
            calculator.PrintWelcome();

            int sum = calculator.Add(7, 3);
            Console.WriteLine($"Add(7, 3): {sum}");
            Console.WriteLine($"Multiply(6, 4): {calculator.Multiply(6, 4)}");
            Console.WriteLine($"Multiply(6): {calculator.Multiply(6)}");
            Console.WriteLine();

            // ---- Task 3: Created a class called ParameterDemo with methods that demonstrate the use of ref, out, and params keywords.
            ParameterDemo demo = new ParameterDemo();

            int score = 5;
            demo.Increase(ref score);               // ref keyword required at the call
            Console.WriteLine($"Score after Increase(ref): {score}");

            demo.GetFullName(out string fullName);  // out keyword required at the call
            Console.WriteLine($"Full name from out: {fullName}");

            Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");
            Console.WriteLine();


            // ---- Task 4: Created a class called player with a default constructor and a parameter constructor ----//
            Player defaultPlayer = new Player();
            Player configuredPlayer = new Player ("Amina", 3, 100);

            Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
            Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");
            Console.WriteLine();

            //---- Task 5: Created a class called Daytype with an enum called DayType that has two values: Weekday and weekend. -----///
            Console.Write("Enter a day (e.g. Sunday): ");
            string? dayInput = Console.ReadLine();
            string day = dayInput?.Trim() ?? "";

            DayType dayType = day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||  day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)  ? DayType.Weekend : DayType.Weekday;

            Console.WriteLine($"It is: {dayType}");

            Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
            Book secondBook = firstBook with
            {
                Title = "The Lord of the Rings",
                Price = 19.99
            };

            Console.WriteLine($"First book: {firstBook}");
            Console.WriteLine($"Second book: {secondBook}");

            (string title, string author, double price) = secondBook;
            Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
            Console.WriteLine();


            // ---- Task 6: Demonstrated a bug in calculating percentage due to integer division. ----//
            int marks = ReadNumber("Enter marks: ");
            int total = ReadNumber("Enter total: ");

            if (total == 0)
            {
                Console.WriteLine("Total must be greater than zero.");
            }
            else
            {
                double buggyPercentage = marks / total * 100;
                double correctPercentage = (double)marks / total * 100;

                Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
                Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
                Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
            }
            Console.WriteLine();
            Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

            static int ReadNumber(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string? input = Console.ReadLine();
                    if (int.TryParse(input, out int value) && value >= 0)
                    {
                        return value;
                    }
                    Console.WriteLine("Please enter a valid whole number.");
                }
            }


        }
    }
}
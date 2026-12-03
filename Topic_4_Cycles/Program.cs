namespace Topic_4_Cycles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //////////////// Level 1 ////////////////
            ///

            // Task 1
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(i);
            }

            // Task 2
            int userN, summN = 0;

            Console.Write("Enter a positive number: ");
            if (!int.TryParse(Console.ReadLine(), out userN) || userN <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            for (int i = 1; i <= userN; i++)
            {
                summN += i;
            }
            Console.WriteLine("Summ = " + summN);


            //////////////// Level 2 ////////////////
            ///

            // Task 5
            const string correctPassword = "CSharp123";
            string userPassword = "";
            while (userPassword != correctPassword)
            {
                Console.Write("Enter password: ");
                userPassword = Console.ReadLine();
                if (userPassword == correctPassword)
                {
                    Console.WriteLine("Access granted!");
                    break;
                }
                Console.Clear();
                Console.WriteLine("Incorrect password. Try again.");
            }


            //////////////// Level 3 ////////////////
            ///

            // Task 9
            int scores;
            double score, summScores = 0;

            Console.Write("How many grades do you want to enter? ");
            if (!int.TryParse(Console.ReadLine(), out scores) || scores <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            for (int i = 1; i <= scores; i++)
            {
                Console.Write($"Grade {i}: ");
                if (!double.TryParse(Console.ReadLine(), out score) || score < 0 || score > 100)
                {
                    Console.WriteLine("Incorrect score. Try again.");
                    --i;
                    continue;
                }
                summScores += score;
            }
            Console.WriteLine("Summ grade: " + summScores +
                "\nAverage grade: " + (summScores / scores));

            // Task 10
            Console.Write("Enter height: ");
            if (!int.TryParse(Console.ReadLine(), out int height) || height <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            Console.Write("Enter width: ");
            if (!int.TryParse(Console.ReadLine(), out int width) || width <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= width; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }


        }
    }
}

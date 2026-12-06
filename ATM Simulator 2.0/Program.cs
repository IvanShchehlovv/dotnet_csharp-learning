namespace ATM_Simulator_2._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal balance = 1000m;
            int choice;
            decimal amount;
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.Write($"===== ATM SIMULATOR 2.0 =====" +
                    $"\r\n\r\n1. Check balance" +
                    $"\r\n2. Deposit money" +
                    $"\r\n3. Withdraw money" +
                    $"\r\n4. Exit" +
                    $"\r\n\r\nChoose an option:");
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input");
                    Thread.Sleep(1000);
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine($"Current balance: {balance} PLN");
                        Thread.Sleep(1000);
                        continue;

                    case 2:
                        Console.Write("Enter deposit amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
                        {
                            balance += amount;
                            Console.WriteLine("\nDeposit successful!" +
                                $"\nNew balance: {balance} PLN");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input");
                        }
                        Thread.Sleep(1000);
                        continue;

                    case 3:
                        Console.Write("Enter withdrawal amount: ");
                        if (!decimal.TryParse(Console.ReadLine(), out amount))
                        {
                            Console.WriteLine("Erorr...");
                        }
                        else if (amount > 0 && balance >= amount)
                        {
                            balance -= amount;
                            Console.WriteLine("\nSuccessful withdrawal of funds" +
                                $"\nNew balance: {balance} PLN");
                        }
                        else
                        {
                            Console.WriteLine("\nInsufficient funds!" +
                                $"\nCurrent balance: {balance} PLN");
                        }
                        Thread.Sleep(1000);
                        continue;

                    case 4:
                        Console.WriteLine("\nThank you for using ATM Simulator!" +
                            "\nGoodbye!");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid input");
                        Thread.Sleep(1000);
                        continue;
                }

            }
        }
    }
}

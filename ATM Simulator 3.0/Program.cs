namespace ATM_Simulator_3._0
{
    internal class Program
    {

        static void ShowMenu()
        {
            Console.Clear();
            Console.Write($"===== ATM SIMULATOR 3.0 =====" +
                $"\r\n\r\n1. Check balance" +
                $"\r\n2. Deposit money" +
                $"\r\n3. Withdraw money" +
                $"\r\n4. Exit" +
                $"\r\n\r\nChoose an option:");
        }

        static int GetMenuChoice()
        {
            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice) ||
                choice < 1 ||
                choice > 4)
            {
                Console.WriteLine("Invalid input");
                Thread.Sleep(1000);
                return -1;
            }
            return choice;
        }

        static void ShowBalance(decimal balance)
        {
            Console.WriteLine($"\nCurrent balance: {balance} PLN");
            Thread.Sleep(1000);
        }

        static decimal Deposit(decimal balance)
        {
            decimal amount;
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
            return balance;
        }

        static decimal Withdraw(decimal balance)
        {
            decimal amount;
            Console.Write("Enter withdrawal amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out amount) || amount < 0)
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
            return balance;
        }

        static void Main(string[] args)
        {
            decimal balance = 1000m;
            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();

                int choice = GetMenuChoice();

                switch (choice)
                {
                    case 1:
                        ShowBalance(balance);
                        break;

                    case 2:
                        balance = Deposit(balance);
                        break;

                    case 3:
                        balance = Withdraw(balance);
                        break;

                    case 4:
                        Console.WriteLine("Goodbye!");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}

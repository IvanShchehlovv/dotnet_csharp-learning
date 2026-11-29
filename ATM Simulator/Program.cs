namespace ATM_Simulator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal balance = 1000m;
            int choice;
            decimal amount;

            Console.Write("""
                ===== ATM SIMULATOR =====

                1. Check balance
                2. Deposit money
                3. Withdraw money
                4. Exit

                Choose an option: 
                """);

            int.TryParse(Console.ReadLine(), out choice);

            switch (choice)
            {
                case 1:
                    Console.WriteLine($"\nCurrent balance: {balance} PLN");
                    break;
               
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
                        Console.WriteLine("Erorr...");
                    }
                    break;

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
                    break;

                case 4:
                    Console.WriteLine("\nThank you for using ATM Simulator!" +
                        "\nGoodbye!");
                    return;

                default:
                    Console.WriteLine("\nWrong choice");
                    break;
            }

        }
    }
}

namespace Topic_5_Methods
{
    internal class Program
    {

        static int CalculateSquare(int number)
        {
            return number * number;
        }

        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        static decimal CalculateTotal(decimal price, int quantity, decimal discount)
        {
            return price * quantity - ((price * quantity) / 100 * discount);
        }

        static int Add(int a, int b)
        {
            return a + b;
        }
        static int Add(int a, int b, int c)
        {
            return a + b + c;
        }
        static double Add(double a, double b)
        {
            return a + b;
        }

        static void ShowProduct(
            string name,
            decimal price,
            int quantity = 1,
            string currency = "PLN")
        {
            Console.WriteLine($"\nProduct name — {name};" +
                $"\r\nPrice — {price};" +
                $"\r\nQuantity — {quantity};" +
                $"\r\nCurrency — {currency}.\n\n");
        }
        static void Main(string[] args)
        {
            // Task 3

            int result = CalculateSquare(5);
            Console.WriteLine(result);

            // Task 4
            Console.WriteLine(IsEven(10)); // true
            Console.WriteLine(IsEven(7));  // false

            // Task 7
            decimal total = CalculateTotal(150m, 2, 10m);
            Console.WriteLine(total); // 270

            // Task 8
            Console.WriteLine(Add(12, 124));
            Console.WriteLine(Add(12, 124, 7));
            Console.WriteLine(Add(123d, 93d));

            // Task 9
            ShowProduct("Keyboard", 150m);
            ShowProduct("Mouse", 80m, 2);
            ShowProduct("Monitor", 900m, 1, "EUR");

            // Task 10
            ShowProduct(currency: "EUR",
                quantity: 2,
                price: 3500m,
                name: "Laptop");

            
        }
    }
}

namespace Day01AllInputs
{
    class Program
    {
        static void Main(string[] args)
        {
            // ========== DATA TYPES ==========
            Console.WriteLine("=== DATA TYPES ===");

            // Regular string
            string regularString = "This is text";
            Console.WriteLine("Regular string: " + regularString);

            // @-string (verbatim string - ignores escape characters)
            string verbatimString = @"C:\Users\file path \ or regular expressions";
            Console.WriteLine("@-string: " + verbatimString);

            // Numbers
            int wholeNumber = 42;
            double decimalNumber = 3.14159;
            bool isTrue = true;

            Console.WriteLine($"Int: {wholeNumber}");
            Console.WriteLine($"Double: {decimalNumber}");
            Console.WriteLine($"Bool: {isTrue}");


            // ========== OPERATORS ==========
            Console.WriteLine("\n=== OPERATORS ===");

            int a = 10;
            int b = 3;

            Console.WriteLine($"Addition: {a} + {b} = {a + b}");
            Console.WriteLine($"Subtraction: {a} - {b} = {a - b}");
            Console.WriteLine($"Multiplication: {a} * {b} = {a * b}");
            Console.WriteLine($"Division: {a} / {b} = {a / b}");
            Console.WriteLine($"Modulo: {a} % {b} = {a % b}");


            // ========== USER INPUT ==========
            Console.WriteLine("\n=== USER INPUT ===");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine($"Hello, {name}! You are {age} years old.");


            // ========== SWITCH STATEMENT ==========
            Console.WriteLine("\n=== SWITCH STATEMENT ===");

            Console.Write("Enter a day number (1-7): ");
            int day = int.Parse(Console.ReadLine());

            string dayName;
            switch (day)
            {
                case 1:
                    dayName = "Monday";
                    break;
                case 2:
                    dayName = "Tuesday";
                    break;
                case 3:
                    dayName = "Wednesday";
                    break;
                case 4:
                    dayName = "Thursday";
                    break;
                case 5:
                    dayName = "Friday";
                    break;
                case 6:
                    dayName = "Saturday";
                    break;
                case 7:
                    dayName = "Sunday";
                    break;
                default:
                    dayName = "Invalid day";
                    break;
            }

            Console.WriteLine($"Day {day} is {dayName}");


            // ========== STRING FORMATTING ==========
            Console.WriteLine("\n=== STRING FORMATTING ===");

            double price = 19.99;
            int quantity = 5;
            double total = price * quantity;

            // Standard numeric format strings
            Console.WriteLine($"Price: {price:C}");           // Currency
            Console.WriteLine($"Quantity: {quantity:D5}");    // Decimal with padding
            Console.WriteLine($"Total: {total:F2}");          // Fixed-point 2 decimals
            Console.WriteLine($"Percentage: {0.75:P}");       // Percentage


            // Keep console open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

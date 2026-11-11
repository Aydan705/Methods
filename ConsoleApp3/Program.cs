using System.Security.Cryptography;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("------------------------------------------------------------------");
            PrintBookLabel("The Great Gatsby", "F. Scott Fitzgerald");
            Console.WriteLine("------------------------------------------------------------------");
            Console.WriteLine(CreateBookLabel("The Great Gatsby", "F. Scott Fitzgerald"));
            Console.WriteLine("------------------------------------------------------------------");
            PrintOrderTotal(10.5, 3);
            Console.WriteLine("------------------------------------------------------------------");
            Console.WriteLine(CalculateTotal(10.5D, 3));
            Console.WriteLine("------------------------------------------------------------------");
            PrintSavingsPlan(5, 2.5);
            Console.WriteLine("------------------------------------------------------------------");
            Console.WriteLine(CreateSavingsPlan(5, 2.5));
            Console.WriteLine("------------------------------------------------------------------");
            PrintPasswordResult("password123");
            Console.WriteLine("------------------------------------------------------------------");
            Console.WriteLine(IsValidPassword("password123"));
            Console.WriteLine("------------------------------------------------------------------");
            PrintReceipt(new int[] { 10, 15, 70 });
            Console.WriteLine("------------------------------------------------------------------");
            Console.WriteLine($"Total cost {CalculateGroupTotal(new int[] { 10, 15, 70 })}");


        }

        #region Task1
        static void PrintBookLabel(string bookName, string bookAuthor)
        {
            Console.WriteLine($"Book Name : {bookName} " +
                $"\nBook Autor : {bookAuthor}");
        }
        static String CreateBookLabel(string bookName, string bookAuthor)
        {
            return $"Book Name : {bookName} " +
                    $"\nBook Autor : {bookAuthor}";
        }

        #endregion
        #region Task2
        static void PrintOrderTotal(double price, int num)
        {
            Console.WriteLine(price * num);
        }
        static decimal CalculateTotal(double price, int num)
        {
            return (decimal)(price * num);
        }
        #endregion
        #region Task3
        static void PrintSavingsPlan(int days, double dailyAmount)
        {
            for (int i = 1; i <= days; i++)
            {
                Console.WriteLine($"Day {i}: ${dailyAmount * i}");
            }
        }
        static string CreateSavingsPlan(int days, double dailyAmount)
        {
            string plan = "";
            for (int i = 1; i <= days; i++)
            {
                plan += $"Day {i}: ${dailyAmount * i}\n";
            }
            return plan;
        }
        #endregion
        #region Task4
        static void PrintPasswordResult(string password)
        {
            if (password.Length < 8)
            {
                Console.WriteLine("Password is too short.");
            }
            else
            {
                bool checkDigit = false;
                foreach (var item in password)
                {
                    if (char.IsDigit(item))
                    {
                        checkDigit = true;
                    }
                    else
                    {
                        checkDigit = false;
                    }
                }
                if (checkDigit)
                {
                    Console.WriteLine("Password is valid.");
                }
                else
                {
                    Console.WriteLine("Password must contain at least one digit.");
                }
            }
        }

        static bool IsValidPassword(string password)
        {
            if (password.Length < 8)
            {
                return false;
            }
            else
            {
                bool checkDigit = false;
                foreach (var item in password)
                {
                    if (char.IsDigit(item))
                    {
                        checkDigit = true;
                    }
                    else
                    {
                        checkDigit = false;
                    }
                }
                return checkDigit;
            }
        }
        #endregion
        #region Task5
        static void PrintReceipt(int[] ages)
        {
            int sum = 0;
            foreach (int age in ages)
            {
                if (age < 12)
                {
                    sum += 4;
                }
                else if (age >= 12 && age <= 64)
                {
                    sum += 8;
                }
                else
                {
                    sum += 6;
                }
            }
            Console.WriteLine($"Tickets: {ages.Length}" +
                $"\nTotal cost: ${sum}");

            #endregion

        }
        static decimal GetTicketPrice(int age)
        {
            if (age < 12)
            {
                return 4;
            }
            else if (age >= 12 && age <= 64)
            {
                return 8;
            }
            else
            {
                return 6;
            }
        }
        static decimal CalculateGroupTotal(int[] ages)
        {
            decimal total = 0;
            foreach (int age in ages)
            {
                total += GetTicketPrice(age);
            }
            return total;
        }
    }
}

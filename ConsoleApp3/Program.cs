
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
Console.WriteLine("------------------------------------------------------------------");
PrintAverage(new int[] { 3, 4, 5, 6, 7, 8, 9 });
Console.WriteLine("------------------------------------------------------------------");
Console.WriteLine($"Massivin ededi ortasi : {CalculateAverage(new int[] { 3, 4, 5, 6, 7, 8, 9 })}");
Console.WriteLine("------------------------------------------------------------------");
PrintWithNegativesReplaced(new int[] { 3, -2, -4, 4, 0, 9, -5 });
Console.WriteLine();
Console.WriteLine("------------------------------------------------------------------");
int[] result = ReplaceNegativesWithZero(new int[] { 3, 3, -2, -4, 4, 0, 9, -5 });
foreach (var item in result)
{
    Console.Write($"{item}, ");
}
Console.WriteLine();
Console.WriteLine("------------------------------------------------------------------");
PrintTemperatureChanges(new int[] { 18, 21, 19, 19, 10, 21});
Console.WriteLine();
Console.WriteLine("------------------------------------------------------------------");
int[] result1 = GetTemperatureChanges(new int[] { 18, 21, 19, 19, 10, 21 });
foreach (var item in result1)
{
    Console.Write($"{item}, ");
}




#region Task1
void PrintBookLabel(string bookName, string bookAuthor)
{
    Console.WriteLine($"Book Name : {bookName} " +
        $"\nBook Autor : {bookAuthor}");
}
String CreateBookLabel(string bookName, string bookAuthor)
{
    return $"Book Name : {bookName} " +
            $"\nBook Autor : {bookAuthor}";
}

#endregion
#region Task2
void PrintOrderTotal(double price, int num)
{
    Console.WriteLine(price * num);
}
decimal CalculateTotal(double price, int num)
{
    return (decimal)(price * num);
}
#endregion
#region Task3
void PrintSavingsPlan(int days, double dailyAmount)
{
    for (int i = 1; i <= days; i++)
    {
        Console.WriteLine($"Day {i}: ${dailyAmount * i}");
    }
}
string CreateSavingsPlan(int days, double dailyAmount)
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
void PrintPasswordResult(string password)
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
                break;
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

bool IsValidPassword(string password)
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
            break;
        }
    }
return checkDigit;
    }
}
#endregion
#region Task5
void PrintReceipt(int[] ages)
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
}
        

        
decimal GetTicketPrice(int age)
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
decimal CalculateGroupTotal(int[] ages)
{
    decimal total = 0;
    foreach (int age in ages)
    {
        total += GetTicketPrice(age);
    }
    return total;
}
#endregion
#region Task6
void PrintAverage(int[] arr)
{
    double sum = 0;
    double average = 0;
    if (arr.Length>=1)
    {
        foreach (var item in arr)
        {
            sum += item;
        }
        average = sum / arr.Length;
        Console.WriteLine($"Massivin ededi ortasi : {average}");
    }
    else
    {
        Console.WriteLine( "Massivin uzunlugu kifayet deyil.");
    }

}
double CalculateAverage(int[] arr)
{
    double sum = 0;
    double average = 0;
    if (arr.Length >= 1)
    {
        foreach (var item in arr)
        {
            sum += item;
        }
        average = sum / arr.Length;
        return average;
    }
    else
    {
        return 0;
    }
}

#endregion
#region Task7
void PrintWithNegativesReplaced(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] < 0)
        {
            arr[i] = 0;
        }

        Console.Write($"{arr[i]}, ");
    }
}
int[] ReplaceNegativesWithZero(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] < 0)
        {
            arr[i] = 0;
        }
    }
    return arr;
}
#endregion
#region Task8
void PrintTemperatureChanges(int[] arr)
{
    int [] temp = new int[arr.Length-1];
    for (int i = 1; i < arr.Length; i++)
    {
        temp[i - 1] = arr[i] - arr[i - 1];
    }
    foreach (var item in temp)
    {
        Console.Write($"{item}, ");
    }
}
int[] GetTemperatureChanges(int[] arr)
{
    int[] temp = new int[arr.Length - 1];
    for (int i = 1; i < arr.Length; i++)
    {
        temp[i - 1] = arr[i] - arr[i - 1];
    }
    return temp;
}
#endregion
using System;
using System.Globalization;

Worker[] workers = new Worker[5];



Console.WriteLine("Введення даних для 5 працівників:");
for (int i = 0; i < workers.Length; i++)
{
    Console.WriteLine($"\nПрацівник №{i + 1}:");
    workers[i] = new Worker();

    try
    {
        Console.Write("Прізвище та ініціали: ");
        workers[i].FullName = Console.ReadLine() ?? "";

        Console.Write("Вік: ");
        workers[i].Age = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Зарплата: ");
        workers[i].Salary = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Дата прийняття на роботу (ДД.ММ.РРРР): ");
        workers[i].HireDate = DateTime.ParseExact(Console.ReadLine() ?? "", "dd.MM.yyyy", CultureInfo.InvariantCulture);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка введення даних: {ex.Message}");
        i--;
        continue;
    }
}



for (int i = 0; i < workers.Length - 1; i++)
{
    for (int j = i + 1; j < workers.Length; j++)
    {
        if (string.Compare(workers[i].FullName, workers[j].FullName, StringComparison.OrdinalIgnoreCase) > 0)
        {
            Worker temp = workers[i];
            workers[i] = workers[j];
            workers[j] = temp;
        }
    }
}



try
{
    Console.Write("\nВведіть стаж роботи для пошуку (у роках): ");
    int targetExperience = int.Parse(Console.ReadLine() ?? "0");
    if (targetExperience < 0)
    {
        throw new ArgumentException("Стаж не може бути від'ємним.");
    }

    Console.WriteLine($"\nПрацівники зі стажем більше {targetExperience} років:");
    int currentYear = DateTime.Now.Year;
    bool found = false;

    for (int i = 0; i < workers.Length; i++)
    {
        int experience = currentYear - workers[i].HireDate.Year;
        if (experience > targetExperience)
        {
            Console.WriteLine($"{workers[i].FullName} (Стаж: {experience} років)");
            found = true;
        }
    }

    if (!found)
    {
        Console.WriteLine("Таких працівників не знайдено.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка: {ex.Message}");
}



Console.WriteLine("\n\n\nЗавдання 2 - Калькулятор:");
try
{
    Console.Write("Введіть перше число: ");
    double num1 = double.Parse(Console.ReadLine() ?? "0");

    Console.Write("Введіть операцію (+, -, *, /): ");
    string operation = Console.ReadLine() ?? "";

    Console.Write("Введіть друге число: ");
    double num2 = double.Parse(Console.ReadLine() ?? "0");

    double result = 0;

    if (operation == "+") result = Calculator.Add(num1, num2);
    else if (operation == "-") result = Calculator.Sub(num1, num2);
    else if (operation == "*") result = Calculator.Mul(num1, num2);
    else if (operation == "/") result = Calculator.Div(num1, num2);
    else throw new InvalidOperationException("Некоректна операція.");

    Console.WriteLine($"Результат: {result}");
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка калькулятора: {ex.Message}");
}



class Worker
{
    private string fullName = "";
    private int age;
    private double salary;
    private DateTime hireDate;


    public string FullName
    {
        get { return fullName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Прізвище не може бути порожнім.");
            }
            fullName = value;
        }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 18 || value > 100)
            {
                throw new ArgumentOutOfRangeException("Вік повинен бути в межах від 18 до 100 років.");
            }
            age = value;
        }
    }

    public double Salary
    {
        get { return salary; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException("Зарплата не може бути меншою за 0.");
            }
            salary = value;
        }
    }

    public DateTime HireDate
    {
        get { return hireDate; }
        set
        {
            if (value > DateTime.Now)
            {
                throw new ArgumentException("Дата прийняття на роботу не може бути в майбутньому.");
            }
            hireDate = value;
        }
    }
}



class Calculator
{
    public static double Add(double a, double b) => a + b;

    public static double Sub(double a, double b) => a - b;

    public static double Mul(double a, double b) => a * b;

    public static double Div(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Ділення на нуль неможливе.");
        }
        return a / b;
    }
}
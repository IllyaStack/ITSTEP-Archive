using System;

public delegate double Operations(double a, double b);

public class Calculator
{
    //Non
    public double Add(double a, double b)
    {
        return a + b;
    }

    public double Sub(double a, double b)
    {
        return a - b;
    }

    //Static
    public static double Div(double a, double b)
    {
        if (b != 0)
            return a / b;
        else
        {
            Console.WriteLine("Error: Division by zero!");
            return double.NaN;
        }
    }

    public static double Mult(double a, double b)
    {
        return a * b;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Calculator calc = new Calculator();
        Operations op = null;

        while (true)
        {
            Console.WriteLine("Select an operation:");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Divide");
            Console.WriteLine("4. Multiply");
            Console.WriteLine("5. Exit");

            string choice = Console.ReadLine();
            if (choice == "5")
                break;

            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            switch (choice)
            {
                case "1":
                    op = calc.Add;
                    break;
                case "2":
                    op = calc.Sub;
                    break;
                case "3":
                    op = Calculator.Div;
                    break;
                case "4":
                    op = Calculator.Mult;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue;
            }

            double result = op(num1, num2);
            Console.WriteLine($"Result: {result}");
            Console.WriteLine();
        }
    }
}

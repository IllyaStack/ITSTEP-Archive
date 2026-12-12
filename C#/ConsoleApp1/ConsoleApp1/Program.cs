using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static System.Console;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            double a, b;

            Console.Write("a = ");
            a = Convert.ToDouble(Console.ReadLine());

            b = Math.Sqrt((2 * a + Math.Sin(Math.Abs(3 * a))) / 3.56);

            Console.WriteLine("b = {0:f5}", b);
            Console.WriteLine($"b = {x:f5}");
            WriteLine("x = " + x);

            int number, digit1, digit2;

            Write("number = ");
            number = Convert.ToInt32(Console.ReadLine());
            
            if (number <10 || number > 99)
            {
                WriteLine("Etwas zu schreiben.");
                return;
            }

            digit1 = number / 10;
            digit2 = number % 10;

            if (digit1 + digit2 > 10)
                WriteLine("2");
            else
                WriteLine("1");





            Console.ReadKey();
        }
    }
}

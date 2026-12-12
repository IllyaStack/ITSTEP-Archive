using System;
using System.Timers;
using System.Diagnostics;

using static System.Console;

using Microsoft.Win32;

// підключити наш простір імен 
using ConsoleApp7;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Функція Main() - її потрібно прибрати 
            CalcFigures calcFigures = new CalcFigures();

            double res = calcFigures.AreaCircle(2.5);
            WriteLine("res = {0:f2}", res);

            res = CalcFigures.VolumeSphere(3.8);
            WriteLine("res = {0:f3}", res);

            res = ConsoleApp7.CalcFigures.AreaRectangle(1.1,3.3,5.5,5.8);
            WriteLine("res = {0:f2}", res);
        }
    }
}

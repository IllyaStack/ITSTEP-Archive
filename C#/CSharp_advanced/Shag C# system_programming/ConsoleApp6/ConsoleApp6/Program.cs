using System;
using System.Timers;
using System.Diagnostics;

using static System.Console;

using Microsoft.Win32;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Тема: Реєстр.

            // Отримати типи даних з реєстру, які зареєстровані
            string[] names = Enum.GetNames(typeof(RegistryValueKind));
            foreach (string n in names) 
                WriteLine(n);

            // Отримати список гілок реєстру
            string[] namesHive = Enum.GetNames(typeof(RegistryHive));
            WriteLine("\n");
            foreach (string n in namesHive)
                WriteLine(n);
        }
    }
}

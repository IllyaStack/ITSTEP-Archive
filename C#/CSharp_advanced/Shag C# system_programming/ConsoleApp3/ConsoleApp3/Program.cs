
using System.Diagnostics;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Тема: Мова запитів PLINQ

            // Запити на мові LINQ
            // Parallel Language Integrated Query
            // PLINQ застосовується для досягнення паралелізму всередині LINQ-запиту.
            // Основа PLINQ - статичний клас ParallelEnumerable - System.Linq.

            // Головний метод підстановки - AsParallel()
            // public static ParallelQuery AsParallel(IeEnumerable, ...)

            // Масив з 1 млн. елементів 
            int[] data = new int[1_000_000];

            // Заповнити масив додатніми числами
            for (int i = 0; i < data.Length; i++)
                data [i] = i;
            // Ввести ряд від'ємних значень 
            data[3000] = -1;
            data[50000] = -2;
            data[380000] = -3;
            data[470000] = -4;
            data[690000] = -5;
            data[890000] = -6;
            //data[990000] = -7;

            // Запит LINQ
            var negValues = from val in data
                            where val < 0
                            select val;
            Stopwatch sw = new Stopwatch();
            sw.Start();
            foreach (int val in negValues)
                Console.Write(val + " ");
            sw.Stop();
            
            Console.WriteLine("\nLINQ: {0}", sw.Elapsed.TotalSeconds);

            // Запит PLINQ
            var negValues2 = from val in data.AsParallel()
                            where val < 0
                            select val;
            sw.Reset();
            sw.Start();
            foreach (int val in negValues2)
                Console.Write(val + " ");
            sw.Stop();

            Console.WriteLine("\nPLINQ: {0}", sw.Elapsed.TotalSeconds);
        }
    }
}

using static System.Console;
using System;
using System.Threading;

namespace Exam
{
    class Data
    {
        public static int[] AI; // Масив даних
        public static int count; // Кількість парних чисел
        public static int sum; // Сума елементів масиву
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            

            Write("Enter n: ");
            int n = int.Parse(ReadLine());
            Write("Enter min: ");
            int min = int.Parse(ReadLine());
            Write("Enter max: ");
            int max = int.Parse(ReadLine());

            WriteLine("---- Main thread started. -----");

            Thread thread1 = new Thread(() => FormArray(n, min, max));
            Thread thread2 = new Thread(() => CountEvenNumbers());
            Thread thread3 = new Thread(() => CalculateSum());
            Thread thread4 = new Thread(() => ReverseArray());
            Thread thread5 = new Thread(() => PrintArray());

            thread1.Start();
            thread1.Join();

            new Thread(() => PrintArray()).Start();

            thread2.Start();
            thread2.Join();

            thread3.Start();
            thread3.Join();

            thread4.Start();
            thread4.Join();

            thread5.Start();
            thread5.Join();

            WriteLine("--- Main thread finished ----");
        }

        static void FormArray(int n, int min, int max)
        {
            Random random = new Random();
            Data.AI = new int[n];
            for (int i = 0; i < n; i++)
                Data.AI[i] = random.Next(min, max + 1);
            WriteLine("FormArray.Method => .......... Ok!");
        }

        static void CountEvenNumbers()
        {
            Data.count = 0;
            foreach (int num in Data.AI)
                if (num % 2 == 0)
                    Data.count++;
            WriteLine($"CountOdd.Id = {Data.count} => Ok!");
        }

        static void CalculateSum()
        {
            Data.sum = 0;
            foreach (int num in Data.AI)
                Data.sum += num;
            WriteLine($"Sum.Id = {Data.sum} => Ok!");
        }

        static void ReverseArray()
        {
            Array.Reverse(Data.AI);
            WriteLine("Array reversing => .......... Ok!");
        }

        static void PrintArray()
        {
            WriteLine("Data.AI => " + string.Join(" ", Data.AI));
        }
    }
}

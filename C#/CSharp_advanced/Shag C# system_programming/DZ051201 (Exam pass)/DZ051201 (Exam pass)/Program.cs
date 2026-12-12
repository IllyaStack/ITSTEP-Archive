using static System.Console;
using System;
using System.Threading;

namespace DZ051201__Exam_pass_
{
    internal class Program
    {
        private static int[] sharedArray = new int[10];
        static void Main(string[] args)
        {
            Random random = new Random();
            for (int i = 0; i < sharedArray.Length; i++)
                sharedArray[i] = random.Next(1, 21);
            WriteLine("Array before: \n" + string.Join("  ", sharedArray));
            WriteLine(new string('-', 21));

            Thread thread1 = new Thread(IncrementArray);
            Thread thread2 = new Thread(IncrementArray);
            Thread thread3 = new Thread(IncrementArray);

            thread1.Start();
            thread2.Start();   
            thread3.Start();

            thread1.Join();
            thread2.Join();
            thread3.Join();

            WriteLine("Array after: \n" + string.Join("  ", sharedArray));
            WriteLine(new string('-', 21));
        }
        static void IncrementArray()
        {
            for (int i = 0; i < sharedArray.Length; i++)
                Interlocked.Add(ref sharedArray[i], 5);
        }
    } 
}

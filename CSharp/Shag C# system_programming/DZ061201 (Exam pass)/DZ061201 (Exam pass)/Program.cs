using static System.Console;
using System;
using System.Threading;

namespace DZ061201__Exam_pass_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WriteLine("--- Main thread ---");

            Thread thread1 = new Thread(ShowTime1);
            Thread thread2 = new Thread(ShowTime2);

            thread1.Start();
            thread2.Start();

            thread1.Join();
            thread2.Join();

            WriteLine("--- End of main thread ---");
        }

        static void ShowTime1()
        {
            Timer timer = new Timer(state =>
            {
                WriteLine($"Time: {DateTime.Now:HH:mm:ss}");
            }, null, 0, 1000); 

            Thread.Sleep(6000); 
            timer.Dispose();
        }

        static void ShowTime2()
        {
            Timer timer = new Timer(state =>
            {
                WriteLine($"Date: {DateTime.Now:yyyy-MM-dd}. Time: {DateTime.Now:HH:mm:ss:fff}");
            }, null, 0, 1000); 

            Thread.Sleep(6000);
            timer.Dispose();
        }
    }
}

using System;
using System.Threading;

namespace DZlast__Exam_pass_
{ 
    class Program
    {
        static bool work = true;
        static void Timer1()
        {
            while (work)
            {
                string currentTime = DateTime.Now.ToString("HH:mm:ss");
                Console.WriteLine($"Time: {currentTime}");
                Thread.Sleep(1000);
            }
        }

        static void Timer2()
        {
            while (work)
            {
                DateTime now = DateTime.Now;
                string datePart = now.ToString("yyyy-MM-dd");
                string timePart = now.ToString("HH:mm:ss:fff");
                Console.WriteLine($"Date: {datePart}. Time: {timePart}");
                Thread.Sleep(1000);
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("--- Main thread ---");

            Thread thread1 = new Thread(Timer1);
            Thread thread2 = new Thread(Timer2);

            thread1.Start();
            thread2.Start();

            Thread.Sleep(10000);

            work = false;

            Console.WriteLine("--- End of main thread ---");
        }
    }
}

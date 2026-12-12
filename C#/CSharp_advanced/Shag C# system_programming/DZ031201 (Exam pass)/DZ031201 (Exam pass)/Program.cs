using System;
using System.Collections.Generic;
using System.Threading;
using static System.Console;

namespace DZ031201__Exam_pass_
{
    internal class Program
    {
        private static List<int> sharedArray = new List<int>();
        private static Semaphore semaphore = new Semaphore(1, 1);

        static void Main(string[] args)
        {
            Thread producerThread = new Thread(Producer);
            Thread consumerThread = new Thread(Consumer);

            producerThread.Start();
            producerThread.Join(); 

            consumerThread.Start();
            consumerThread.Join(); 
        }

        static void Producer()
        {
            while (true)
            {
                semaphore.WaitOne(); 

                if (sharedArray.Count >= 10)
                {
                    semaphore.Release();
                    break;
                }
                int startIndex = sharedArray.Count;
                sharedArray.Add(startIndex);
                sharedArray.Add(startIndex + 1);
                WriteLine($"Array + [2] => {string.Join("  ", sharedArray)}");
                semaphore.Release();
            }
        }

        static void Consumer()
        {
            while (true)
            {
                semaphore.WaitOne(); 
                if (sharedArray.Count <= 5)
                {
                    semaphore.Release();
                    break;
                }
                sharedArray.RemoveAt(sharedArray.Count - 1);
                WriteLine($"Array - [1] => {string.Join("  ", sharedArray)}");
                semaphore.Release(); 
            }
        }
    }
}

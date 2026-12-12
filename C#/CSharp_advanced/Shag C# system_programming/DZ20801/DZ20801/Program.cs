using System;
using System.Linq;
using static System.Console;
using System.Threading;

namespace DZ20801
{
    internal class Program
    {
        static int[] sharedArray = new int[10];

        static ManualResetEvent eventPrintSource = new ManualResetEvent(false);
        static ManualResetEvent eventMultiply = new ManualResetEvent(false);
        static ManualResetEvent eventPrintAfterMultiply = new ManualResetEvent(false);
        static ManualResetEvent eventSort = new ManualResetEvent(false);

        static void Main()
        {
            Random random = new Random();
            for (int i = 0; i < sharedArray.Length; i++)
                sharedArray[i] = random.Next(1, 11);

            Thread thread1 = new Thread(MultiplyArray);
            Thread thread2 = new Thread(SortArray);
            Thread thread3 = new Thread(PrintArray);

            thread3.Start(eventPrintSource);
            thread1.Start();   
            thread2.Start();   
            eventPrintSource.Set();
            thread1.Join();
            thread2.Join();
            thread3.Join();
        }

        static void MultiplyArray()
        {
            eventPrintSource.WaitOne(); 
            for (int i = 0; i < sharedArray.Length; i++)
            {
                sharedArray[i] *= -2;
                Thread.Sleep(50); 
            }
            eventPrintAfterMultiply.Set(); 
        }

        static void SortArray()
        {
            eventPrintAfterMultiply.WaitOne();
            Array.Sort(sharedArray);
            Array.Reverse(sharedArray); 
            eventSort.Set(); 
        }

        static void PrintArray(object state)
        {
            ManualResetEvent currentEvent = (ManualResetEvent)state;
            currentEvent.WaitOne();

            WriteLine("Source array:");
            WriteLine(string.Join(" ", sharedArray));

            eventMultiply.Set();

            eventPrintAfterMultiply.WaitOne(); 
            WriteLine("Array after *-2:");
            WriteLine(string.Join(" ", sharedArray));

            eventSort.WaitOne(); 
            WriteLine("Array after sorting:");
            WriteLine(string.Join(" ", sharedArray));
        }
    }
}

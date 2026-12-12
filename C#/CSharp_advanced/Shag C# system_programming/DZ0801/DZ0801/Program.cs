using System;

using static System.Console;
using System.Threading;

namespace DZ0801
{
    internal class Program
    {
        static int[] sharedArray = new int[10];
        static Mutex mutex = new Mutex();
        static int summe = 0;

        static void SortArray(int[] array)
        {
            mutex.WaitOne();
            for (int i = 0; i < array.Length - 1; i++)
                for (int j = 0; j < array.Length - i - 1; j++)
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
            mutex.ReleaseMutex();
        }

        static void Summe(int[] array){
            mutex.WaitOne();  
            for (int i = 0; i < 3; i++) summe += array[i];
            mutex.ReleaseMutex(); 
        }

        static void Main(string[] args)
        {
            Random random = new Random();
            for (int i = 0; i < sharedArray.Length; i++)
                sharedArray[i] = random.Next(1, 11);

            WriteLine("Array before edit: ");
            WriteLine(string.Join(", ", sharedArray));

            Thread sortingThread = new Thread(() => SortArray(sharedArray));
            sortingThread.Start();
            sortingThread.Join();

            WriteLine("------------------------------");
            WriteLine("Array after edit: ");
            WriteLine(string.Join(", ", sharedArray));

            Thread sumThread = new Thread(() => Summe(sharedArray));
            sumThread.Start();
            sumThread.Join();
            Summe(sharedArray);
            WriteLine("Summe: {0}", summe);
        }
    }
}

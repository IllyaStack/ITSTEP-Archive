using System.Diagnostics;
using static System.Console;

namespace Task2
{
    internal class Program
    {

        public static int[] arrayData;

        // Метод, дані в якому будуть розпалалелені
        public static void LoopBody(int i)
        {

            arrayData[i] = 10;
            arrayData[i] *= 2;

            /*if (arrayData[i] % 5 == 0)
            {
                arrayData[i] = 10;
                arrayData[i] *= 2;
            }
            if (arrayData[i] % 5 == 1)
            {
                arrayData[i] = 20;
                arrayData[i] *= 2;
            }
            if (arrayData[i] % 5 == 2)
            {
                arrayData[i] = 30;
                arrayData[i] *= 2;
            }
            if (arrayData[i] % 5 == 3)
            {
                arrayData[i] = 40;
                arrayData[i] *= 2;
            }
            if (arrayData[i] % 5 == 4)
            {
                arrayData[i] = 50;
                arrayData[i] *= 2;
            }*/
        }
        static void Main(string[] args)
        {
            // Тема: Паралельне програмування. Клас Parallel
            //      Розпалалелення даних. Метод For()

            // Метод For() розпалалелює дані в складних циклах

            // public static ParallelLoopResult For(int fromInclusive, int toExclusive,
            //                                      Action<T> body);

            // fromInclusive - початкове значення змінної керування циклом.
            //                 Це є ітераційне або індексне значення;

            // toExclusivew - значення на 1 більше кінцевого значення змінної керування циклом
            //                [1...10] => 1, 11.

            // body - метод, що визначає тіло циклу.
            // Параметр body сумісний з делегатом
            // public delegate void Action<T>(T obj);

            // Task, Task<T>

            // 1. Створити масив з 200 мільйонів елементів
            arrayData = new int[200_000_000];

            // 2. Ініціалізувати дані масиву 
            for (int i = 0; i < arrayData.Length; i++)
                arrayData[i] = i;

            // 3. Виконати перетворення 
            //    Перетворення виконуються
            //    - звичайним циклом for
            //    - методом Parallel.For()

            // Stopwatch - виконує заміри часу
            Stopwatch sw = new Stopwatch();

            // 3.1 Метод Parallel.For()

            sw.Start(); // Зафіксувати час
            Parallel.For(0, arrayData.Length, LoopBody);
            sw.Stop(); // Знову зафіксувати

            // вивести час за який виконалася команда

            WriteLine("Parallel.For(): {0}", sw.Elapsed.TotalSeconds);

            // очищення

            sw.Reset();

            // 3.2 Цикл for 

            sw.Start(); // Зафіксувати час
            for (int i = 0; i < arrayData.Length; i++)
                LoopBody(i);
            sw.Stop(); // Знову зафіксувати

            // вивести час за який виконалася команда

            WriteLine("Loop for(): {0}", sw.Elapsed.TotalSeconds);

        }
    }
}

// Висновок: ми маємо вигравати час завжди, і у цьому випадку, використовуючи розпалалелення при лозгалуженні
// ми можемо добитися виграшу в часі, аж подейкуди з різницею у три рази, якщо ж розкалуження немає, то набагато
// ефективніше використовувати класичний for замість For, без розгалуджень розпаралелена функція дає гірші результати.
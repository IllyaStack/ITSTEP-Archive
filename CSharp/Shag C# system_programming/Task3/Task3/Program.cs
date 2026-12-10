using static System.Console;

namespace Task2
{
    internal class Program
    {
        // Метод, який буде виконуватися у потоці
        static void Method1()
        {
            WriteLine("Method1 - Start.");

            for (int i = 0; i < 6; i++) 
            { 
                WriteLine("Method1: i = {0}", i);
                Thread.Sleep(300);
            }

            WriteLine("Method1 - End.");
        }

        static void Method2()
        {
            WriteLine("\t\t\tMethod2 - Start.");

            for (int i = 0; i < 5; i++)
            {
                WriteLine("\t\t\tMethod2: i = {0}", i);
                Thread.Sleep(300);
            }

            WriteLine("\t\t\tMethod2 - Finish.");
        }

        static void Method3()
        {
            WriteLine("\t\t\t\t\t\tMethod3 - Start.");

            for (int i = 0; i < 10; i++)
            {
                WriteLine("\t\t\t\t\t\tMethod3: i = {0}", i);
                Thread.Sleep(200);
            }

            WriteLine("\t\t\t\t\t\tMethod3 - End.");
        }


        static void Main(string[] args)
        {
            // Тема: Паралельне програмування. Клас Parallel

            // Клас Parallel забезпечує спрощену реалізацію паралельного
            //      виконання коду.
            // Містить методи, які розпалалелюють задачі і дані.

            // Розпалалелення задач
            // Розпалалелення даних в 1 задачі - програміст повинен
            //      визначити коли воно ефективно( коли дані потрібно розпалалелюват )

            // Якщо у нас є послідовність операторів без розгалужень (операторів if),
            // розпалалелення даних неефективне.

            // Методи:
            // - Invoke() - розпалалелення задач (методів);
            // - For() - розпалалелений цикл for. Це є метод розпалалелення даних;
            // - ForEach() - розпалалелений цикл foreach по колекції. Це також метод
            //               розпалалеленя даних.

            // Метод Invoke()
            // public static Invoke(params Actions[] actions);

            // Тим Action це є делегат
            // public delegate void Action();

            // Розпалалелення задач з допомогою класу Parallel:
            WriteLine("------ Mein thread ------");

            Parallel.Invoke(Method1, Method2, Method3); 

            WriteLine("------ End Main thread ------");

        }
    }
}
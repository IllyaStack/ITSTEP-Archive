using static System.Console;

namespace ConsoleApp2
{
    internal class Program
    {
        // Метод, який буде виконуватися у потоці
        public static void Method()
        {
            WriteLine("------- Method started -------");

            for (int i = 0; i < 20; i++)
            {
                Thread.Sleep(200);
                WriteLine("=> {0}", i);
            }

            WriteLine("------- Method end -------");

        }
        

        static void Main(string[] args)
        {
            // Тема: Парелельне програмуваннняю Клас Тask
            //
            // Клас Тask інкапсулює асинхронну операцію (метод).
            // Клас Thread інкапслює потік виконання.
            // Взаємодіють.
            // Асоціюється з 1 операцією в пулі потоків.
            // Пул - фактично це є компроміс між еконмією 
            //     ресурсів і використання багатопотоковості.
            // Конструктор 
            // public Task(Action action);
            //
            // public delegate void Action();
            //
            // Запуск методу:
            // public void Start().

            // Основний потік 
            WriteLine("-------- Main thread --------");

            //Створити об'єкт асинхронної операції або задачі
            Task task = new Task(Method);

            // Запустити задачу на виконання
            task.Start();

            // Задача task не виконалася жодного разу, тому що
            // це асинхронн операція

            // Це затримка - парцює, і асинхронна операція виконується
            // Thread.Sleep(5000);

            // Дочекатись завершення асинхронної операції
            // Метод Wait()
            task.Wait();

            WriteLine("-------- End Main thread --------");

        }
    }
}

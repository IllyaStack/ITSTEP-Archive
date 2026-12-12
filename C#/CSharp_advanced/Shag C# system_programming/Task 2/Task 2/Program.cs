using static System.Console;

namespace Task2
{
    internal class Program
    {
        // Метод, який буде виконуватися у потоці
        public static void Method()
        {
            WriteLine("------- Method started -------");

            for (int i = 0; i < 20; i++)
            {
                Thread.Sleep(1);
                WriteLine("=> {0}", i);
            }

            WriteLine("------- Method end -------");

        }


        static void Main(string[] args)
        {
            // Тема: Використання ідентифікатора задачі в класі Тask
            
            // Основний потік
            WriteLine("-------- Main thread --------");

            // Створити дві задачі

            Task task1 = new Task(Method);
            Task task2 = new Task(Method);

            // Запустити дві задачі на виконання

            task1.Start();
            task2.Start();

            // Вивести поля Id

            WriteLine("task1.Id = " + task1.Id); // Id може бути випадковим
            WriteLine("task2.Id = " + task2.Id); // Id може бути випадковим

            // Затримка
            task1.Wait();
            task2.Wait();

            WriteLine("-------- End Main thread --------");

        }
    }
}
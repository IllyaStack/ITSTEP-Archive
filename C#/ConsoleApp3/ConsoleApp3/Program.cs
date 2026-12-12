using System;
using System.Runtime.CompilerServices;

namespace ConsoleApp3
{

    interface IMyInterface
    {
        int GetRandomInt(int a, int b); // Метод
        double GetAreaCircle(double radius);

    }

    interface IMyInterface2
    {
        double GetPi {  get; } // властивість

        double this[int index]
        { get; set;  }
    }

    // Клас, який реалізує інтерфейс IMyInterface

    class MyClass : IMyInterface
    {
        public double GetAreaCircle(double radius)
        {
            return Math.PI * radius * radius;
        }
        public int GetRandomInt(int a, int b)
        {
            Random rnd = new Random();
            return rnd.Next(a, b+1);
        }      
    }

    class MyClass2 : IMyInterface2
    {
        private double[] AD = { 1, 2, 3, 4, 5.3, 7, 4 };

        public double GetPi
        {
            get { return Math.PI; }
        }

        //public double this(int index)
        //    {

         //   }

    }




    class Program
    {
        static void Main(string[] args)
        {
            // Тема: Інтерфейси 

            // Абстрактний клас - це клас, який містить елементи
            // (властивості, методи, події, індексатори) без реалізації.

            //
            //

            //

            //Якщо наш клас успадковує абстрактний клас
            //
            //
            //
            //
            //
            //

            // Інтерфейс - це абстрактний клас, в якого всі елементи (100%) абстрактні.
            // Отже, всі елементи інтерфейсу повинні бути реалізовані.
            // В інтерфейсі не може бути неабстрактних елементів.

            // Інтерфейс задає протокол (правила) для всіх класів, які його успадковують.

            // Якщо клас реалізує (успадковує) інтерфейс, то цей клас обов'язково повинен
            // реалізовувати всі його елементи. Тобто він повинен дотримуватися протоколу.

            // Побудова великих ієрархій класів починається з побудови інтерфейсів.
            // І всі інші класи повинні реалізовувати ці інтерфейси.
            // 

            // Таким чином інтерфейс описує функціональні можливості без реалізації
            // тобто інтерфейс визначає специфікацію але не реалізацію.

            // ICircleFigure { double GetArea(double radius);}

            // double GetArea(double radius) {...}
            // double get_area(double radius) {...}
            // double getArea(double radius) {...}

            // Інтерфейс впорядковує імена, параметри, послідовність параметрів


            // Особливості інтерфейсів:
            // - в інтерфейсі не можна використовувати реалізацію елементів
            // - неможливо створити екземпляр (об'єкт) інтерфейсу
            // - можна оголосити посилання на інтерфейс
            // - в інтерфейсі не може бути конструкторів
            // - інтерфейс не може містити полів
            // - в інтерфейсі не можна використовувати перевантаження операторів
            // - усі елементи інтерфейсу за замовчуванням є public,
            //   тому слово public не ставиться.

            MyClass myClass = new MyClass();

            IMyInterface mi;
            mi = myClass;
            double x = mi.GetAreaCircle(2.5);
            Console.WriteLine("S = {0:f2}", x);

        }
    }
}
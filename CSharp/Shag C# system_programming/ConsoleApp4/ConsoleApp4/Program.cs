using System;
using System.Timers;
using System.Diagnostics;

using static System.Console;

namespace ConsoleApp4
{
    class UnsafeClass
    {
        public unsafe double Mult2(double* x, double* y)
        {
            return *x * *y;
        }
    }

    // Структура що містить небезпечний код 
    public unsafe struct UnsafeStruct
    {
        public unsafe int* pInt;
        public int* value;
        public unsafe double* x;
    }

    internal class Program
    {
        // Метод що містить небезпечний код 
        public static unsafe void UnsafeMethod()
        {

        }
        static void Main(string[] args)
        {
            // Тема: Небезпечний код. Модифікатор unsafe

            // Небезпечний код - це код, який містить покажчики
            //                   (int*, double*, ...)
            // У мові С# можна також викор. покажчики 
            //
            // У C# код безпечний - використ. т.з. посилання.
            // У нас у програмі є ряд об'єктів (змінних),
            // то викор. посилання можна отримати адреси тільки цих
            // об'єктів (змінних). Інші адреси - недоступні.
            //
            // Покажчик - це така річ, яка підтримує:
            // = - присвоєння, тобто можна вказати будь-яку адресу в ОП;
            // ++, -- - інкремент, декремент;
            // +, -, +=, -=, - зміщення на будь-яку к-сть байт.
            //
            // Мова C/C++ використовує саме покажчики.
            // Тому прийнято вважати мову С++ небезпечною. 
            //
            // Щоб зробити використ. небезпечного коду у С# можливим
            // Потрібно перейти 
            // Project --> ConsoleApp Properties --> Build 

            Write("x = ");
            double x = Convert.ToDouble(ReadLine());
            Write("y = ");
            double y = Convert.ToDouble(ReadLine());

            double z;

            // Блок що містить небезпевний код
            unsafe
            {
                z = (new UnsafeClass()).Mult2(&x, &y);
            }

            Write("z = {0}", z);

        }
    }
}

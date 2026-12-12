using System;
using System.Timers;
using System.Diagnostics;

using static System.Console;

using Microsoft.Win32;

namespace ConsoleApp7
{
    public class CalcFigures
        {
            // Довжина кола
            public double LengthCircle(double radius)
            {
                return 2 * Math.PI * radius;
            }

            // Площа круга
            public double AreaCircle(double radius)
            {
                return Math.PI * radius * radius;
            }

            // Площа прямокутника за його координатами
            public static double AreaRectangle(
                double x1, double y1, double x2, double y2) 
            { 
                double dx = Math.Abs(x1 - x2);
                double dy = Math.Abs(y1 - y2);  
                return dx * dy;
            }

            // Об'єм кулі
            public static double VolumeSphere(double radius) 
            { 
                return 4.0 / 3 * Math.PI * radius * radius * radius;
            }

        }
    public class Program
    {
        // Клас, що містить методи обчислення характеристик геометричних фігур
        

        static void Main(string[] args)
        {
            // Тема: Розробка динамічно-приєднуваних бібліотек

            // Додатки в .Net створюються шляхом об'єднання збірок,
            // а збірками можуть бути файли з роширенням *.exe або *.dll.

            // Ми маємо вихідні коди *.cs-файли.
            // Програміст написав свій код.
            // Щоб передати код у скомпільованому вигляді
            // можна використовувати т.з. динамічно-приєднувані бібліотеки
            // (Dynamic Link Libraries) - DLL
            // Відповідно файли мають розширення *.dll.
            // Це не є текстові файли.

            // Алгоритм роботи програміста, який хоче поділитись
            // своїми функціями з іншими, але не хоче щоб код фунцій
            // був видимий інший.
            // Видимою є тільки частина - заголовок (сигнатура функції).

            // Таким чином програміст може створювати приватні бібліотеки ф-й.

            // Алгоритм розробника:
            // - пишеться код - формується файл *.cs
            // - код компілюється у *.dll-модуль
            // - цей *.dll-модуль передається клієнту, який використ. його ф-ї.

            // Алгоритм клієнта:
            // - отримує *.dll-модуль
            // - підключає цей *.dll-модуль
            // - викликає функції з *.dll-модуля.



        }
    }
}

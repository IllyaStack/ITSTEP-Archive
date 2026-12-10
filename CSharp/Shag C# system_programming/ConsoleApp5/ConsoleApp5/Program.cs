using System;
using System.Timers;
using System.Diagnostics;

using static System.Console;

using Microsoft.Win32;

namespace ConsoleApp5
{
    internal class Program
    {
        //Метод, що буде виводити один елемент реєстру
        static void PrintRegKeys(RegistryKey key)
        {
            //отримати список імен, що є під цим ключем key
            string[] names = key.GetSubKeyNames();

            WriteLine("Підрозділи: {0}", key.Name);

            WriteLine("-----------------------------");

            foreach (string s in names)
                WriteLine(s);
            WriteLine("-----------------------------");
        }
    
        static void Main(string[] args)
        {
            // Тема: Реєстр.

            // Усі програми, які встановлюються в OC Windows
            // реєструються.
            // Тобто їх опис розміщується у реєстрі.
            // Запустити реєстр з командного рядка можна командою
            // regedit

            // У реєстрі є 5 основних розділів 
            // - HKEY_CLASSES_ROOT - містить інформацію про зарееєстровані типи файлів (HKCR).
            // - HKEY_CURRENT_USER - містить налаштування поточного користувача (HKCU).
            // - HKEY_LOCAL_MACHINE - містить параметри конфігурації поточного пристрою (HKLM).
            // - HKEY_USERS - містить усі завантажені профілі користувачів даного ПК (HKU).
            // - HKEY_CURRENT_CONFIG - містить інформацію про профіль обладнання, що використ.
            //                         локальним комп'ютером (HKCC).

            // Типи даннихх які використовуються у реєстрі Windows:
            // REG_SZ - Текстовий рядок фіксованої довжини 
            // REG_DWORD - Дані представлені у вигляді значення, довжина якого 4 байти
            // REG_BINARY - необроблені двійкові дані
            // REG_NONE - дані не визначеного типу
            // ...

            // Робота з реєстром в C# .Net.
            // Щоб працювати з реєстром потрібно підключити 
            // Mictrosoft.Win32

            // Цей простір імен дає нам наступні типи (класи):
            // - Registry - клас, що інкапсулює увесь реєстр;
            // - RegistryKey - рівень ключа до одного вузла в реєстрі; 
            // - RegistryHive - зчислення (enum), що містить назви кожної гілки реєстру;
            // - RegistryKeyPermissionCheck - зчислення, яке визначає, чи виконуються
            //                                перевірки безпеки 
            // - RegistryValueKind - зчислення, яке визначає типи даних, які використ.
            //                       для зберігання значень у реєстрі
            // - RegistyValueOptions - зчислення, яке визначає необов'язкову поведінку
            //                        при поверненні пар "ім'я" - "значення".


            // Приклад, що демонструє нам роботу з реєстром (читання розділів).

            int selectedItem;

            RegistryKey[] regs = new[]
            {
                Registry.ClassesRoot,
                Registry.CurrentUser,
                Registry.LocalMachine,
                Registry.Users,
                Registry.CurrentConfig
            };

            do
            {
                int i = 1;
                WriteLine("Оберіть розділ системного реєстру:");
                foreach(RegistryKey key in regs)
                    WriteLine("{0}.{1}", i++, key.Name);
                WriteLine("0 - Вихід");

                Write("=> ");
                selectedItem = Convert.ToInt32(ReadLine()[0]) - 48;

                if (selectedItem > 0 && selectedItem <= regs.Length)
                    PrintRegKeys(regs[selectedItem - 1]);

            } while (selectedItem != 0);

        }
    }
}

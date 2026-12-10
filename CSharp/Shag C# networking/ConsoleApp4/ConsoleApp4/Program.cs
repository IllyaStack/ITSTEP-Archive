using System.Net;
using static System.Console;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Тема Кінцева точка. Класи EndPoint та IEndPoint.
            // і є необхідною при роботі з класом Socket.
            // Кінцева точка:
            // - IP-адресу (описується класом IPAddress)
            // - номер порта - визначає визначену службу на пристрої 

            // Створення кінцевої точки - клас Dns
            // З допомогою класу Dns можна отримати доменні імена.
            // КОжному доменному імені в мережі співставлена адреса.
            // Для співставлення зрозумілого доменого імені (itstep.org)
            // з числовою Internet адресою (192.168.1.1) використовується
            // Dns.GetHostEntryAsync()
            // Запитує Dns-сервер
            // Що таке Dns-сервер?
            // Ви хочете створити свій веб-сайт:
            // - отримати хостинг (своє місце в мережі Інтернет)
            // - отримати ім'я сайт -> це ім'я потрібно зареєструвати в мережі
            //
            // google.com - зайнято
            // усі доменні імена усіх сайтів - унікальні
            // Отже, ці імена десь зареєстровані - на Dns-серверах.

            // Задача. Отримати IP-адресу сервера itstep.org

            IPHostEntry entry = Dns.GetHostEntryAsync("itstep.org").Result;
            IPAddress iPAddress = entry.AddressList[0]; 
            WriteLine("IP address of itstep.org is: " + iPAddress);

            //
            var hostName = Dns.GetHostName();
            IPHostEntry localhost = Dns.GetHostEntry(hostName);

            // IP-adress IPv6
            IPAddress localIPAddress = localhost.AddressList[0];
            WriteLine(localIPAddress.ToString());




        }
    }
}

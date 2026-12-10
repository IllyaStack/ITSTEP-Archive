using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

using System.Net.Http;
using System.Text.Json;
using System.Net.Http.Json;

using static System.Console;

namespace ConsoleApp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Тема: Класи HttpWebRequest, HttpWebResponse

            // Метод, що створює екземпляр:
            // HttpWebRequest httpRequest = WebRequest.Create("...");

            // Отримати відповідь:
            // HttpWebResponse httpResponse = httpRequest.GetResponse();
            // ...
            // Закрити з'єднання
            // httpResponse.Close();

            // Створення екземпляру методом CreateHttp()
            // HttpWebRequest httpRequest = WebRequest.CreateHttp("http://...");

            // Метод GetResponse() дає наступну інф-ю з сервера:
            // 1. Кількість байт, що повертається сервером 
            //    long ContentLength { get; }
            // 2. Заголовки, що зв'язані з даною відповіддю
            //    WebHeaderCollection Headers { get; }
            // 3. Тип вмісту відповіді
            //    string ContentType { get; }
            // 4. Дата і час останньої зміни вмісти відповіді
            //    DateTime LastModiefied { get; }
            // 5. Метод (GET, POST, ...), що використовується для отримання відповіді
            //    string Method { get; }
            // 6. Версія протоколу HTTP, що отримана з відповіді
            //    Version ProtocolVersion { get; }
            // 7. URI ресурсу, що дав відповідь на запит
            //    Uri ResourceUri { get; }
            // 8. Ім'я сервера, який відправив відповідь
            //    string Servet { get; }
            // 9. Стан відповіді 
            //    HttpStatusCode StastusCode { get; }   -> 200
            // 10. Опис стану відповіді 
            //     string StatusDescription { get; }    -> OK
            // 11. Інші властивості

            // Приклад зчитування інформації з сервера.

            // 1. Ініціалізувакти новий екземпляр WebRequest для заданої адреси URI
            HttpWebRequest httpWebRequest =
                WebRequest.CreateHttp("http://www.itstep.org");

            // 2. Отримати відповідь з Інтернет-ресурсу
            HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();

            // 3. Вивести інформацію, яка була отримана з серверa
            // 3.1. Статус відповіді
            WriteLine("Code: {0}, Description: {1}",
                (int)httpWebResponse.StatusCode, httpWebResponse.StatusDescription); ;

            // 3.2. Отримати метод, що використовувався при отриманні відповіді 
            WriteLine("Method to response: " + httpWebResponse.Method);

            // 3.3. Адреса, що використовувалася при отримані відповіді 
            WriteLine("Response URI: " + httpWebResponse.ResponseUri);

            // 3.4. Версія протоколу
            WriteLine("Protocol version: " + httpWebResponse.ProtocolVersion);

            // 3.5. Назва сервера
            WriteLine("Server: " + httpWebResponse.Server);

            // 3.6. Тип контенту 
            WriteLine("Content type: " + httpWebResponse.ContentType);

            // 3.7. Кількість зчитаного контенту 
            WriteLine("Content length: " + httpWebResponse.ContentLength);

            // 3.8. Кодування
            WriteLine("Content encoding: " + httpWebResponse.ContentEncoding);

            // 3.9. Дата останньої модифікації контенту 
            WriteLine("Last modified: " + httpWebResponse.LastModified);

            // 3.10. Вивести заголовки, що асоціюються з даною відповіддю сервера
            WriteLine("-----------------------");
            WriteLine("Headers: ");
            WebHeaderCollection headerCollection = httpWebResponse.Headers;

            foreach (var item in headerCollection)
                WriteLine(item);
            WriteLine("-----------------------");

            // Файли cookie 
            WriteLine("Cookies: ");
            CookieCollection cookieCollection = httpWebResponse.Cookies;

            foreach (var item in cookieCollection)
                WriteLine(item);
            WriteLine("-----------------------");

            httpWebResponse.Close();

        }
    }
}
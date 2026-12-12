using static System.Console;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

using System.Net.Http;
using System.Text.Json;
using System.Net.Http.Json;

namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Тема: Класи HttpWebRequest, HttpWebResponse, WebRequest, WebResponse.

            // Читання веб-сторінки з сервера. Сторінка задана URL-адресою

            // 1. Ініціалузвати екземпляр WebRequest для заданої URI-схеми
            WebRequest request = WebRequest.Create("https://www.itstep.org");

            // 2. Якщо сервер вимагатиме, то встановити облікові дані
            request.Credentials = CredentialCache.DefaultCredentials;

            // 3. Отримати відповідь від сервера
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            // 4. Відобразити статус отриманої відповіді 
            WriteLine("Status: {0} => {1}", response.StatusDescription, (int)response.StatusCode);

            // 5. Отримати потік, що містить контент, який повертається сервером
            Stream dataStream = response.GetResponseStream();

            // 6. Використати reader для швидкого доступу до потоку
            StreamReader reader = new StreamReader(dataStream);

            // 7. Прочитати вміст потоку
            string responseFromServer = reader.ReadToEnd();

            // 8. Відобразити вміст
            WriteLine(responseFromServer);

            // 9. Очистити потоки
            reader.Close();
            dataStream.Close();
            response.Close();

        }
    }
}

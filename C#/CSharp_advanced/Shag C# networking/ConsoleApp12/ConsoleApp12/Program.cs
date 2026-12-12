using static System.Console;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp12
{
    internal class Program
    {

        // Асинхронний метод, який читає сторінку з заданого
        // веб-ресурсу і виводить її на екран
        static async Task<int> DownloadMainPageAsync(string url)
        {
            WriteLine("Start downloading...");

            // Створюємо клієнта 
            var client = new HttpClient();

            // Отримати вміст сторінки у вигляді набору байт
            byte[] content = await client.GetByteArrayAsync(url);

            // Конвертуваи вміст сторінки з byte[] в sring

            string contentStr = Encoding.UTF8.GetString(content);

            // Вивести

            WriteLine(contentStr);

            WriteLine("\n\n ...Finishing downloading...");

            return content.Length;

        }


        static async void Main(string[] args)
        {
            // Тема: Протокол HTTP.

            // Протокол HTTP має т.з. методи HTTP-запиту.

            // Методи запимту відрізняються наступними факторами: 
            // 1. Ідемпотентність () - Метод вважається ідемпотентим,
            //    якщо для декількох ідентичних запитів ефект дії на сервері такий самий
            //    як ефект дії для одного запиту.
            // 2. Кешування - наявність кешування передбачає використання відповіді у
            //    спеціальному кеші (область пам'яті). Може бути повторне використання.
            // 3. Безпечність - метод запиту вважається безпечним, якщо він не змінює
            //    стан ресурсу до якого робиться запит.

            // Тема: Протокол HTTPClient. прочитати веб сторінку

            // Задано URL-адресу веб-сторінки. Потрібно зчитати HTMLcode цієї сторінки

            Task<int> downloading = DownloadMainPageAsync("https://www.itstep.org");

            int bytesLoaded = await downloading;

            WriteLine("bytesLoaded: {0}", bytesLoaded);

        }
    }
}

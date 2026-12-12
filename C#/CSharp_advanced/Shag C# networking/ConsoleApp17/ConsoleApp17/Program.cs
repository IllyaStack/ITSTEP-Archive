using System.Net;
using System.Text;
using System.Net.Http.Json;

using static System.Console;

namespace ConsoleApp17
{
    class Program
    {
        static void ReadHTMLPage(string page)
        {
            // 1. Створити об'єкт запиту типу WebRequest
            //    задається сторінка як URI
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(page);

            // 2. Відправити сформований запит та отримати на нього відповідь
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            // 3. На основі відповіді response отримати екземпляр потоку даних
            Stream inputStream = response.GetResponseStream();

            // 4. Прочитати та відобразити вміст сторінки на основі URI
            for (int i = 1; ; i++)
            {
                // зчитати один байт
                int ch = inputStream.ReadByte();

                // якщо кінець потоку читання, то ch буде рівне -1
                if (ch == -1)
                    break;
                // вивести прочитаний символ
                Write((char)ch);

                // зупинити потік, якщо прочитано 1000 символів
                if (i % 1000 == 0)
                {
                    WriteLine("Press any key to continue.");
                    ReadKey();
                }
            }
        }

        static void Main(string[] args)
        {

            // Тема: HttpWebRequest, HttpWebResponse.
            // Зчитування веб-сторінку з заданого ресурсу.

            ReadHTMLPage("http://www.itstep.org");

        }
    }
}

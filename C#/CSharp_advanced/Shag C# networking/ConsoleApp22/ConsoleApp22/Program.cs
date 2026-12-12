using System.Net;
using System.Text;

using static System.Console;

namespace ConsoleApp22
{
    class Program
    {

        static void ReadFolderFromFTPServer()
        {
            // 1. Створити екземпляр 
            FtpWebRequest
                request =
                (FtpWebRequest)WebRequest.Create(@"ftp://userftp%40bestprog.net@bestprog.net/");

            // 2. Встановити метод LIST протоколу FTP для отримання детального списку файлів
            //    на FTP-сервері
            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

            // 3. Задати логін + пароль
            request.Credentials = new NetworkCredential(@"userftp@bestprog.net", @"7SHyS79V");
            
            // 4. Отримати відповідь сервера 
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();

            // 5. Отримати потік, що містить відповідть відправлених даних з FTP-сервера
            Stream responseStream = response.GetResponseStream();

            // 6. Створити новий екземпляр StreamReader для читання отримання даних 
            //    з сервера
            StreamReader reader = new StreamReader(responseStream);

            // 7. Прочитати усі символи потоку у вигляді рядкя
            string s = reader.ReadToEnd();

            // 8. Вивід
            WriteLine(s);

            // 9. Вивести статус операції
            WriteLine("Directory list complete, status: {0}", response.StatusDescription);

            // 10. Закрити потоки
            response.Close();
            reader.Close();
        }

        static void Main(string[] args)
        {
            // Тема: Протокол FTP.

            // Приклад виведення вмісту каталогу (папки) на FTP-сервері
            // який заданий адресою

            ReadFolderFromFTPServer();

        }
    }
}

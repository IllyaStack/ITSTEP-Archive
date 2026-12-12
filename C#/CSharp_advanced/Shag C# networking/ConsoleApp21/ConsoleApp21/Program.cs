using System.Net;
using System.Text;

using static System.Console;

namespace ConsoleApp21
{
    class Program
    {

        //
        static void ReadFileUsingFTP()
        {
            // 1. Створити екземпляр FtpWebRequest
            FtpWebRequest
                request = (FtpWebRequest)WebRequest.Create(
                    @"ftp://userftp%40bestprog.net@bestprog.net/incoming/test.txt");

            // 2. Встановити метод на завантаження файлів 
            request.Method = WebRequestMethods.Ftp.DownloadFile;

            // 3. Налаштувати логін і пароль 
            request.Credentials =
                new NetworkCredential(@"userftp@bestprog.net",@"7SHyS79V");

            // 4. Отримати відповідь від сервера 
            FtpWebResponse response
                = (FtpWebResponse)request.GetResponse();

            // 5. Отримати потік відповіді
            Stream responseStream = response.GetResponseStream();

            // 6. Зберігаємо файл на дсику там де є наш *.ехе-файл
            //    а також паралельно виводимо його вміст на екран.
            //    Створити потік
            FileStream fs = new FileStream("newTest.txt", FileMode.Create);
            
            // буфер
            byte[] buffer = new byte[1024];
            int size = 0;

            WriteLine("Content of file: ");

            // Цикл читання 
            while ((size = responseStream.Read(buffer, 0, buffer.Length))>0)
            {
                // Записати дані буферу на диск
                fs.Write(buffer, 0, size);

                // Вивести на екран
                // тож конвертуємо у стрінг:
                // string <= byte[]
                string s = Encoding.UTF8.GetString(buffer,0,buffer.Length);
                WriteLine(s);
            }

            fs.Close();
            response.Close();

            WriteLine("End of loading file.");
        }

        static void Main(string[] args)
        {
            // Тема: Протокол FTP.

            /* File Transfer Protocol
            // У .Net - класи FtpWebRequest, FtpWebResponse
            // Базові класи: WebRequest, WebResponse

            // З FTP ще також можна працювати з допомогою класу HttpClient.

            // Приклад читання текстового файлу з сайту bestprog.net
            // з викорст. класів FtpWebRequest, FtpWebResponse.

            // Попередньо на сервері bestprog.net було створено
            // FTP-акаунт, який має доступ до папки public_ftp цього сайту.
            // У папці public_ftp попередньо було створено підпапку incoming 
            // У цю підпапці було скопійовано файл "test.txt".
            // Наша програма повинна прочитати вміст цього файлу.

            // На FTP-папку на сервері ожна перейти звичайним File Explorer
            // або іншим файловим менеджером (Far, Total Commander, ...).

            // Є 2 способи підключення до FTP-сервера через файловий менеджер:
            // 1. Вказати логін userftp@bestprog.net + пароль, який був створений
            //    для цього логіну.
            // 2. Вказати логін anonymous + паролем є ваша верефікована електронна пошта  // !!! способ не є безпечним бо будь хто може так зробити !!! */

            // Якщо ми хочем підключитись з програмного коду до FTP-папки
            // на сервері то потрібно мати:
            // 1. Логін на сервері (userftp@bestprog.net в нашому, конкретно цьому випадку)
            // 2. Пароль для цього логіну: ххххххххх
            // 3. Шлях до папки в якій розміщується файл, який хочемо прочитати 
            //    /home/bestprog/domains/bestprog.net/public_ftp/
            //    або
            //    розміщення файлу на сервері
            //    ftp://userftp%40bestprog.net@bestprog.net/incoming/text.txt

            ReadFileUsingFTP();

        }
    }
}
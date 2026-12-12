using System.Net;
using System.Text;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Net.Mime;

using static System.Console;

namespace ConsoleApp20
{
    class Program
    {
        // Метод, що відправляє електронну пошту з однієї адреси на іншу
        // через SMTP-сервер mail.bestprog.net

        static void CreateMessageWithAttachment(string server)
        {
            // 1. Створити екземпляр MailMessage
            MailMessage message = new MailMessage(
                @"oleg766@yahoo.com", // from
                @"oleg766@yahoo.com", // to
                @"Microsoft sms", // theme
                @"Hello Oleg this is Microsoft." // message
                );


            //------Додавання файлу до повідомлення
            //Файл, який може бути вкладенням
            string file = "TextFile1.txt";

            //Створити файлове вкладення
            Attachment data = new Attachment(file, MediaTypeNames.Application.Octet);

            //Додати вкладений файл
            message.Attachments.Add(data);

            // 2. Створити екземпляр SmtpClient
            SmtpClient smtpClient = new SmtpClient();

            // 3. Налаштувати облікові дані (credentials), які потрібні серверу.
            //    Попередньо на хостингу (сервері) bestprog.net було створено 
            //    нову електронну пошту user@bestprog.net.
            //    Після створення пошти сервер видав такі налаштування:

            smtpClient.Credentials =
                new NetworkCredential("user@bestprog.net", @"QNNrcT2Ut3DFZb6YvGFU");
            smtpClient.Port = 587;
            smtpClient.Host = "mail.bestprog.net";
            smtpClient.UseDefaultCredentials = false;

            try
            {
                smtpClient.Send( message );
            }
            catch (Exception ex)
            {
                WriteLine(ex.Message);
            }

            // Відобразити значення диспозиції контенту на основі 
            // MIME-протоколу
            ContentDisposition cd = data.ContentDisposition;
            WriteLine("Диспозиція контенту: ");
            WriteLine(cd.ToString());
            WriteLine("Ім\'я вкладеного файлу: {0}", cd.FileName);
            WriteLine("Розмір вкладення: {0}", cd.Size);
            WriteLine("Дата створення вкладеного файлу: {0}", cd.CreationDate);
            WriteLine("Дата модифікації вкладеного файлу: {0}", cd.ModificationDate);
            WriteLine("Дата читання вкладеного файлу: {0}", cd.ReadDate);
            WriteLine("Повідомлення inline: {0}", cd.Inline);

            data.Dispose();

        }

        static void Main(string[] args)
        {
            /* Тема: Протокол SMTP. Електронна пошта.

            // Протокол SMTP - протокол, призначений для перес. ел. пошти
            // Використовується та іншими агентами передачі повідомлень 
            // В поєднанні з SMTP використовується протоколи POP3 & IMAP
            // IMAP - це Internet Message Access Protocol
            // POP3 - Post Office Protocol Version 3

            // POP3 - протокол, який приймає повідомлення. Клієнти ел. пошти
            // отримують поштові повідомлення з віддаленого сервера
            // на основі TCP-з'єднання.

            // IMAP - протокол доступу для обміну повідомленнями. Цей протокол 
            // надає ширші можливості порівняно з POP3. Листи зберігаються
            // на сервері.

            // Клас MailMessage 
            // Простір імен: System.Net.Mail;
            // Екземпляри класу MailMessage викор. для створ. повідомлень
            // електр. пошти, які потім можуть бути передані з використанням
            // класу SmtpClient.

            // Тема: Протокол SMTP. Електронна пошта. Клас MailMessage
            // Клас SmtpClient.

            // Простір імен:  System.Net.Mail
            // Екземпляри класу MailMessage викор. для створ. повідомлень
            // електр. пошти, які потім можуть бути передані з використ. 
            // класу SmtpClient.

            // Конструктор MailMessage класу отримує:
            // - адреса відправника (myemail@gmail.com)
            // - адреса отримувача
            // - тема повідомлення
            // - текст повідомлення електронної пошти.
            // Опційно можна прикріпити один або декілька файлів

            // Властивості:
            // - Attachments - колекція вкладень (файл, група файлів, потік Stream);
            // - Body - осн. текст повідомлення
            // - CC - колекція адрес, що містять отримувачів копії даного повідомлення
            // - To - колекція адрес, що містять отримувачів повідомлення
            // - From - адреса відправника даного повідомлення
            // - Subject - рядок теми даного повідомлення.

            // Клас SmtpClient - конструктори:
            // SmtpClient()
            // SmtpClient(string? host)
            // SmtpClient(string? host, int port);      => mail.itstep.org : 11000

            // Як задати хост і порт:
            // - конструктором 
            // - властивості типу Host або Port
            // - XML-файл конфігурації

            // Властивості класу SmtpClient:
            // 1. Credentials - облікові дані (автентифікація відпрвника)
            // 2. EnableSsl - чи використовує протокол SSL
            // 3. Host 
            // 4. Port
            // 5. Timeout - проміжок часу (час тайм-ауту) після виклику 
            //              SmtpClient.Send() - 100 секунд за замовч.
            // 
            // Методи:
            // 1. Send()
            //    public void Send(MailMessage message);
            // 2. Dispose() - відправляє повідомлення QUIT на SMTP-сервер.
            //                Правильно завершує TCP-підключення.





            // На хостинку сайта bestprog.net було створено електронну пошту

            // user@bestprog.net.
            // Для цієї пошти сервер генерує наступні дані:
            // - ім'я користувача: user@bestprog.net
            // - пароль: 
            // - POP/IMAP-сервер: mail.bestprog.net
            // - SMTP-сервер: mail.bestprog.net
            // - порт: 587

            */              
            // Відправник -> mail.bestprog.net -> Одержувач 
            // myemail1@gmail.com -> mail.bestprog.net -> other1@gmail.com

            CreateMessageWithAttachment(@"mail.bestprog.net");

        }
    }
}

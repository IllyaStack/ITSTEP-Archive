using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using static System.Console;

namespace ConsoleApp7
{
    class Program
    {
        // Метод, що створює клієнта
        // Послідовність кроків:
        // 1. Створити екземпляр кінцевої точки IEndPoint
        // 2. Створити сокет SocketType.Stream та протокол Tcp
        // 3. Встановити з'єднання з хостом шляхом виклику методу 
        //    ConnectAsync().
        // 4. Цикл очікування 
        //      4.1. Відправка повідомлення серверу
        //      4.2. Вивід на консоль відправленого повідомлення
        //      4.3. Ініціалізація буферу
        //      4.4. Отримання відповіді і вивід цієї відповіді на екран
        // 5. Виклик метод Shutdown().

        static void CreateClient()
        {
            // Отримати ім'я локального комп'ютера            
            var hostName = Dns.GetHostName();

            // Отримати інформацію про хост на основі імені
            IPHostEntry localhost = Dns.GetHostEntryAsync(hostName).Result;

            // Отримати IP-адресу локальної машини
            IPAddress localIPAddress = localhost.AddressList[0];

            // Створити кінцеву точку
            IPEndPoint iPEndPoint = new IPEndPoint(localIPAddress, 11000);

            // Створити клієнта як сокет
            Socket socketClient = new Socket(iPEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

            // Встановити з'єднання з віддаленим хостом
            socketClient.ConnectAsync(iPEndPoint);

            // Цикл відправки повідомлень
            while (true)
            {
                // Відправити повідомлення
                var message = "Hello from client!!!";
                // Конвертувати повідомлення у масив байт
                var messageBytes = Encoding.UTF8.GetBytes(message);

                // Відправка SendAsync()
                socketClient.SendAsync(messageBytes, SocketFlags.None);

                // Написати повідомлення
                WriteLine("Socket client sent message: " + message);

                // Після відправки, сервер повинен дати відповідь,
                // що він отримав. Нехай відповіддю буде фраза "OK".
                // Для цього потрібно буфер, в який буде записано відповідь сервера.
                // Отримати відповідь від сервера можна з допомогою методу Receive().

                // буфер
                var buffer = new byte[1024];
                var received = socketClient.ReceiveAsync(buffer, SocketFlags.None).Result;

                // string <= byte[]
                var response = Encoding.UTF8.GetString(buffer, 0, received);

                // Перевірити, чи сервер відповів словом OK
                if (response == "OK")
                {
                    WriteLine("Socket client received response message: " + response);
                    break;
                }
            }

            // Метод Shutdown() - блокує передачу та отримання даних для об'єкту Socket.
            // Значення Shutdown.Both - відключає об'єкт socketClient як від прийому,
            // так і від передачі
            socketClient.Shutdown(SocketShutdown.Both);
        }

        // Метод, який створює сервер
        // Послідовність дій:
        // 1. Створити кінцеву точку IPEndPoint
        // 2. Створити екземпляр нового об'єкту Socket для
        //    заданої кінцевої точки
        // 3. Викликати метод Socket.Bind() для зв'язування
        //    сокету з мережевою адресою (кінцевою точкою)
        // 4. Викликати метод Socket.Listen() для прослуховування
        //    вхідних підключень
        // 5. Якщо вхідне підключення, то прийняти його методом 
        //    Socket.AcceptAsync()
        // 6. Цикл читання
        //    6.1. Отримати дані (повідомлення) від клієнта - Socket.ReceiveAsync()
        //    6.2. Декодувати повідомлення і вивести його на екран
        //    6.3. Якщо повідомлення завершується "!!!", то відправити
        //         клієнту підтвердження "OK" - метод Socket.SendAsync().
        static void CreateServer()
        {
            // Створити кінцеву точку

            // Сервер створюється адресою 127.0.0.1 - це є localhost
            IPHostEntry iPHostEntry = Dns.GetHostEntryAsync("127.0.0.1").Result;
            IPAddress iPAddress = iPHostEntry.AddressList[0];

            // 1. Кінцева точка
            IPEndPoint iPEndPoint = new IPEndPoint(iPAddress, 11000);

            // 2. Створити сервер
            using Socket socketServer =
                new Socket(iPEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

            // 3. Зв'язати сокет з мережною адресою
            socketServer.Bind(iPEndPoint);

            // 4. Помістити сокет в режим прослуховування
            socketServer.Listen(100);

            // 5. Прийняти вхідне підключення - результатом є прийнятий сокет
            var handler = socketServer.AcceptAsync().Result;

            // 6. Цикл читання повідомлення
            while (true)
            {
                // Буфер для повідомлення
                var buffer = new byte[1024];

                // 6.1. Отримати повідомлення і записати його в buffer
                var received = handler.ReceiveAsync(buffer, SocketFlags.None).Result;

                // 6.2. Декодувати повідомлення
                var response = Encoding.UTF8.GetString(buffer, 0, received);

                // 6.3. Якщо отримано повідомлення "!!!"
                var msg = "!!!";

                if (response.IndexOf(msg) > -1)
                {
                    WriteLine("Socket server received message: " + response);

                    // Відправити клієнту фразу "OK" - повідомлення отримано
                    var ackMessage = "OK";

                    // byte[] <= "OK"
                    var echoBytes = Encoding.UTF8.GetBytes(ackMessage);

                    // відправка
                    handler.SendAsync(echoBytes, SocketFlags.None);

                    // написати, що відбулась відправка повідомлення "OK" з сервера
                    WriteLine("Socket server sent confirm message: " + ackMessage);
                }
            }
        }

        static void Main(string[] args)
        {
            // Тема: Приклад програми взаємодії клієнта та сервера
            //       з використанням класу Socket.

            // У функції Main():
            // - створюється потік сервера;
            // - створюється потік клієнта;
            // - потоки запускаються на виконання.

            Thread thread1 = new Thread(CreateServer);
            Thread thread2 = new Thread(CreateClient);

            // запуск
            thread1.Start();
            thread2.Start();

            thread1.Join();
            thread2.Join();
        }
    }
}

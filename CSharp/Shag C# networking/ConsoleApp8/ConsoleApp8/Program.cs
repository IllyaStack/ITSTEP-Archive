using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using static System.Console;

namespace ConsoleApp8
{
    class Program
    {
        static void Main(string[] args)
        {

            // Тема: Класи TcpClient, TcpListener
            // Демонстрація використання класу TcpListener
            // з програмою Telnet
            // Встановити TcpListener для порту 13000 і localhost
            int port = 13000;
            IPAddress localAddress = IPAddress.Parse("127.0.0.1");

            // Створити екземпляр TcpListener
            TcpListener server = new TcpListener(localAddress, port);

            // Почати прослуховування - метод Start()
            server.Start();

            // На сервер повинні передаватись дані.
            // Дані передаються в деякий буфер.
            byte[] buffer = new byte[256];

            string data = null;  // це дані
            // Цикл прослуховування

            while (true)
            {

                WriteLine("Waiting for connection...");

                // Метод AccepTcpClient() - виконує блокування для очікування
                //                          запитів -> AcceptSocket()

                using TcpClient client = server.AcceptTcpClient();

                // якщо відбулось з'єднання з клієнтом, то виводимо повідомлення

                WriteLine("Connected!");

                // Тепер можна обмінюватись даними
                // Цикл для отримання даних, які були відправлені клієнтом
                // Отримати об'єкт потоку даних

                NetworkStream stream = client.GetStream();

                int i;

                while ((i = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    // Конвертувати дані в байтах в рядок ASCII
                    data = Encoding.ASCII.GetString(buffer, 0, i);
                    WriteLine("Received: {0}", data);

                    // Відправити відповідь
                    data = data + "+";
                    byte[] msg = Encoding.ASCII.GetBytes(data);
                    stream.Write(msg);
                    WriteLine("Sent: {0}", data);
                }

                //server.Stop();

            }
        }
    }
}

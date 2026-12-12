using static System.Console;
using System.Net.Sockets;
using System.Net;
using System.Text;

namespace S1cket
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Тема: Клас Socket

            // Задача. Задано сервер (хост) та порт.
            //   - потрібно зчитати домашню сторінку 

            // 1. Задані сервер та порт та інші елементи
            string server = "itstep.org";
            int port = 80; // це є стандартний порт  
            string strRetPage = null; // сторінка яку потрібно отримати
            Socket tempSocket = null;

            // Клас SocketAddress - зберігає серіалізовану інформацію з класів,
            // що є похідними від абстракного класу EndPoint.
            SocketAddress serializedSocketAddress = null;

            // 2. Отримати відомості про серіалізацію з допомогою SocketAddress 
            IPHostEntry host = Dns.GetHostEntry(server);

            foreach (IPAddress address in host.AddressList)
            {
                // Створити кінцеву точку для адреси address
                IPEndPoint endPoint = new IPEndPoint(address, port);

                // Отримати сокет для адреси address
                tempSocket = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                
                // Метод Connect() - встановлює з'єднання з віддаленим хостом 
                tempSocket.Connect(endPoint);

                // Перевірка, чи з'єднання встановлене
                if (tempSocket.Connected)
                {
                    // Серіалізувати кінцеву точку для отримання об'єкту SocketAddress (зберегти небінарну точку)
                    serializedSocketAddress = endPoint.Serialize();
                    break;
                }
            }
            // Якщо отримано темчасовий сокет, то закрити ойго
            if (tempSocket != null)
                tempSocket.Close();

            // serializedSocketAddress могла не серіалізуватися, тож перевіряємо чи отримано адресу типу
            // SocketAddress
            if (serializedSocketAddress != null)
            {
                // 3. З'єднання через сокет знайдено
                // Сторінка читається через HTTP наступним запитом 
                // GET / HTTP/1.1
                // Host: itstep.org
                // Connection: Close

                // 3.1. Створити рядок запиту на сервер
                Encoding ASCII = Encoding.ASCII;
                string Get = "GET / HTTP/1.1\r\nHost: " +
                    server + "\r\nConnection: Close\r\n\r\n";

                // 3.2. конвертування рядка у масив byte[]
                Byte[] ByteGet = ASCII.GetBytes(Get);

                // 3.3. Створити буфер, в який буде скопійовано 256 байт (має бути кратне 2 в степені n)
                Byte[] BytesReceived = new byte[256];

                // 3.4. Створити клоновану кінцеву точку з оригінальної серіалізованої інформації
                IPEndPoint endPoint = new IPEndPoint(0, 0);
                IPEndPoint clonedEndPoint = (IPEndPoint)endPoint.Create(serializedSocketAddress);

                // 3.5. Створити об'єкт сокету, об'єкт який буде прив'язаний до сервера (для встановлення з'єднання з сервером)
                Socket socket =
                    new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

                // 3.6. Підключитись до клонованої точки 
                socket.Connect(clonedEndPoint);

                // 3.7. Перевірка, чи вдалося підключитись до клонованої точки
                if (socket == null)
                {
                    WriteLine("Connection to cloned endpoint faild.");
                    return;
                }

                // 3.8. Якщо є підключення до клонованої кінцевої точки, відправити на сервер
                // вміст масиву ByteGet
                socket.Send(ByteGet, ByteGet.Length, SocketFlags.None); // можна замість SocketFlags.None просто нуль покласти 

                // 3.9. Отримати вміст домашньої сторінки сервера - метод Receive()
                //      Метод Receive () - повертає кількість прочитаних байт,
                //      якщо прочитано всю сторінку (весь вміст), повернеться нуль.
                int bytes = socket.Receive(BytesReceived, BytesReceived.Length, 0);

                // 3.10. Сформувати рядок виводу, це рядок який буде отримано з сервера
                //       цей рядок вже знаходиться у буфері BytesReceived. (отримана відповідь з сервера вже знаходиться у BytesReceived)
                strRetPage = "Default HTML page on" + server + ":\r\n";
                strRetPage += ASCII.GetString(BytesReceived, 0, bytes);

                // 3.11. Зчитати вміст сторінки наступними порціями по 256 байт
                while (bytes > 0)
                {
                    bytes = socket.Receive(BytesReceived, BytesReceived.Length, 0);
                    strRetPage += ASCII.GetString(BytesReceived, 0, bytes);
                }
                // 3.12. Закрити сокет
                socket.Close();

                // Вивести сторінку, якщо вона завантажена 
                WriteLine(strRetPage);

            }
            else
            {
                WriteLine("Connection faild.");
            }
        }
    }
}
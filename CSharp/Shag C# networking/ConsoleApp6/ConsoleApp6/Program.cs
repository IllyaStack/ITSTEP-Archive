using System.Net;
using System.Text;
using static System.Console;
using System.Net.Sockets;

namespace ConsoleApp6
{ 
    internal class Program
    {
        static void SendHttpRequest()
        {
            // URI-адреса: https://www.itstep.org

            Uri uri = new Uri("https://www.itstep.org");
            int port = 80;

            // Протокол HTTP:
            // GET https://www.itstep.org HTTP/1.0 Host: itstep.org Connectio:Close
            // Побудувати мінімалістичний запит

            byte[] requestBytes =
                Encoding.ASCII.GetBytes(
                    @$"GET {uri.AbsoluteUri} HTTP/1.0 Host: {uri.Host} Connection:Close");

            // Створити і підключити двосторонній сокет
            // Socket.Stream - задає підтримку надійних двохсторонніх потоків байт 
            //                 на основі з'єднання без дублювання даних,
            //                 використовує протокло TCP

            using Socket socket =
                new Socket(SocketType.Stream, ProtocolType.Tcp);
            socket.Connect(uri.Host, port);

            // Відправити запит - метод Socket.Send()
            // За один раз можуть бути передані не всі дані.
            // Тому найкращий варіант - орг-я передачі в циклі.

            int byteSend = 0;

            while (byteSend < requestBytes.Length)
                byteSend +=
                    socket.Send(requestBytes, byteSend,
                    requestBytes.Length - byteSend, SocketFlags.None);

            // Отримати відповідь.
            // Відповідь отримується у байтовий буфер.
            byte[] responseBytes = new byte[250];
            char[] responseChars = new char[250];

            while (true)
            {
                // Отримати дані з сервера з яким зв'язаний наш сокет - Receive()
                // Дані отримуються в масив responseBytes
                int bytesreceived = socket.Receive(responseBytes);
                if (bytesreceived == 0)
                    break;

                // Конвертувати отримані byte[] в масив char[]
                // тут заповнюється масив responseChars символами
                int charCount =
                    Encoding.ASCII.GetChars(responseBytes, 0, bytesreceived,
                    responseChars, 0);

                // Вивести на екран 
                WriteLine(responseChars, 0, charCount);
            }

        }
        static void Main(string[] args)
        {
            SendHttpRequest();

            // Тема: Методи класу Socket.

            // 1. Тип протоколу - зчислення ProtocolType
            // 2. Конструктори потребують таких параментрів
            //    - AddressFamily - схема адресації, яку може використовувати
            //                      екземпляр класу (AppleTalk, FireFox, NetBios, Unix, ...)
            //    - SocketType - тип сокету (Dgram, Raw, Rdm, Seqpacket, Stream, Unknown)
            //    - ProtocolyType - протоколи (IP, IPv4, IPv6, Tcp, Udp, ...)
            // 3. Властивості
            //    - AddressFamily
            //    - ProtocolType
            //    - RemoteEndPoint
            //    - SocketType
            //    - bool EnableBroadCast - вказує, чи може об'єкт відправляти широкомовні пакети 
            // 4. Методи
            //    - Accept - створює новий об'єкт для нового підключення
            //               Socket mySocket = listeningSocket.Accept();
            //    - Bind() - зв'язує об'єкт Socket з локальною кінцевою точкою
            //               aSocket.Bind(aEndPoint);
            //    - Listen() - встановлює об'єкт Socket і стан прослуховування 
            //    - Reseve() - отримує дані зі зв'язаного об'єкту Socket
            //    - Send() - передає дані у підключений об'єкт Socket
            //    - Close() - закриває підключення Socket і звільняє усі зв'язані 
            //                з ним ресурси
            //    Асинхронні методи мають префікси Begin... та End...
            //    BeginAccept(), EndAccept(), BeginRecieve(), EndReceive(), ...
        }
    }
}

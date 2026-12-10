using static System.Console;
using System.Net.Sockets;
using System.Net;
using System.Text;

namespace S0cket
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Тема: Клас Socket

            // Задача.
            // 1. Написати найпростіший код сервера. Сервер - localhost.
            // 2. Запустити сервер на виконання.
            // 3. Запустити програму Telnet (клієнт), і з цієї програми 
            //    викликати команду звертання до сервера.
            // 4. Сервер поверне відповідь, аналіз відповіді.

            // Створити сокер і кінцеву точку, які відповідають localhost
            Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
            IPAddress ip = IPAddress.Parse("127.0.0.1");
            IPEndPoint ep = new IPEndPoint(ip, 1024);

            // Метод Bind() - "прив'язати" сокет і кінцеву точку
            s.Bind(ep);

            // Встановити сокет у режим прослуховування - метод Listen()
            s.Listen(10);

            //
            try
            {
                while (true)
                {
                    // Приєднання нового сокету до даного - метод Accept()
                    // Цей метод блокує даний потік і очікує запит від клієнта
                    // коли буде отримано підключення від клієнта, даний потік
                    // розблоковується і повертається новий об'єкт newSocket.
                    // Тут буде створено інший порт
                    Socket newSocket = s.Accept();

                    // Вивести віддалену кінцеву точку
                    WriteLine(newSocket.RemoteEndPoint.ToString());

                    // Відправити відповідь - метод Send() - відправити поточну дату і час
                    // Відповідь міє бути відправлена як масив byte[]
                    newSocket.Send(Encoding.ASCII.GetBytes(DateTime.Now.ToString()));

                    // Після завершення обміну повідомленнями через сокет, який був отриманий методом
                    // Accept() цей сокет закривається.
                    newSocket.Shutdown(SocketShutdown.Both);

                    // Звільнити сам ресурс сокета 
                    newSocket.Close();
                }
            }
            catch(SocketException ex)
            {
                WriteLine(ex.Message);
            }
        }
    }
}
using System.Net;
using System.Net.Sockets;
using System.Text;
using static System.Console;

namespace ConsoleApp11_UdpClient
{
    internal class Program
    {
        // Метод відправки повідомлення msg на localhost
        // з використанням протоколу UDP
        static void SendToUdpListener(object msg)
        {
            string message = (string)msg;

            // Створити сокет для протоколу UDP
            Socket socket = new Socket(AddressFamily.InterNetwork, 
                SocketType.Dgram, ProtocolType.Udp);
            IPAddress broadcast = IPAddress.Parse("127.0.0.1");

            byte[] sendbuf = Encoding.ASCII.GetBytes(message);
            IPEndPoint endPoint = new IPEndPoint(broadcast, 11000);

            socket.SendTo(sendbuf, endPoint);

            WriteLine("Message sent to the broadcast address.");

        }

        public static void StartListener(object port)
        {
            //
            int listenPort = (int)port;

            UdpClient listener = new UdpClient(listenPort);
            IPEndPoint groupEP = new IPEndPoint(IPAddress.Any, listenPort);

            try
            {
                WriteLine("Waiting for broadcast.");

                byte[] bytes = listener.Receive(ref groupEP);

                // Show sms

                string receivedMsg = Encoding.ASCII.GetString(bytes,0,bytes.Length);

                WriteLine("Received broadcast from {0}, {1}", groupEP, receivedMsg);
            }
            finally
            {
                listener.Close();
            }
        }


        static void Main(string[] args)
        {
            // Приклад використання класу UdpClient
            // Реалізується відправка повідомлення на сервер і
            // прослуховування з'єднання для заданого порту.

            // Відправити дані на сервер localhost
            Thread t1 = new Thread(StartListener);
            Thread t2 = new Thread(SendToUdpListener);

            t1.Start(11000);
            Thread.Sleep(500);
            t2.Start("Hello, World!");
            
            t1.Join();
            t2.Join();

            t1 = new Thread(StartListener);
            t2 = new Thread(SendToUdpListener);

            t1.Start(11000);
            Thread.Sleep(500);
            t2.Start("Network fuckyourselve!");

            t1.Join();
            t2.Join();

        }
    }
}

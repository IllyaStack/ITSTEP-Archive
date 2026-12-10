using System.Net.Sockets;
using System.Net;
using System.Text;

namespace ConsoleApp9
{
    internal class Program
    {

        //Client unsynhronized

        static async void CreateTcpClientAsync()
        {
            var hostname = Dns.GetHostName();

            IPHostEntry localhost = await Dns.GetHostEntryAsync(hostname);
            IPAddress localIpAddress = localhost.AddressList[0];
            IPEndPoint iPEndPoint = new(localIpAddress, 13000);

            using TcpClient client = new();

            await client.ConnectAsync(iPEndPoint);
            await using NetworkStream stream = client.GetStream();

            var buffer = new byte[1024];
            int received = await stream.ReadAsync(buffer);

            // 

            var message = Encoding.UTF8.GetString(buffer, 0, received);
            Console.WriteLine("Message received: {0}", message);
        }

        //Client synchronized 

        public static void CreateTcpClient()
        {
            var hostname = Dns.GetHostName();
            IPHostEntry localhost = Dns.GetHostEntry(hostname);
            IPAddress localIPAddress = localhost.AddressList[0];
            IPEndPoint iPEndPoint = new IPEndPoint(localIPAddress, 13000);

            using TcpClient client = new();
            
            client.Connect(iPEndPoint);
            using NetworkStream stream = client.GetStream();

            var buffer = new byte[1024];
            int received = stream.Read(buffer);

            //

            var message = Encoding.UTF8.GetString(buffer, 0, received);
            Console.WriteLine("Message received: {0}", message);
        }

        static async void CreateTcpListenerAsync() 
        {
            var hostname = Dns.GetHostName();
            IPHostEntry localhost = await Dns.GetHostEntryAsync(hostname);
            IPAddress localIPAddress = localhost.AddressList[0];
            IPEndPoint iPEndPoint = new(localIPAddress, 13000);

            TcpListener listener = new(iPEndPoint);

            try
            {
                listener.Start();
                using TcpClient handler = await listener.AcceptTcpClientAsync();
                await using NetworkStream stream = handler.GetStream();

                var message = $"Current date: {DateTime.Now}";
                var dateTimeBytes = Encoding.UTF8.GetBytes(message);

                await stream.WriteAsync(dateTimeBytes);

                Console.WriteLine("Message sent: {0}", message);
            }
            finally
            {
                listener.Stop();
            }
        }

        public static void CreateTcpListener()
        {
            var hostname = Dns.GetHostName();
            IPHostEntry localhost = Dns.GetHostEntry(hostname);
            IPAddress localIPAddress = localhost.AddressList[0];
            IPEndPoint iPEndPoint = new(localIPAddress, 13000);

            TcpListener listener = new(iPEndPoint);

            try
            {
                listener.Start();
                using TcpClient handler = listener.AcceptTcpClient();
                using NetworkStream stream = handler.GetStream();

                var message = $"Current date: {DateTime.Now}";
                var dateTimeBytes = Encoding.UTF8.GetBytes(message);

                stream.Write(dateTimeBytes);

                Console.WriteLine("Message sent: {0}", message);
            }
            finally
            {
                listener.Stop();
            }
        }

        static void Main(string[] args)
        {
            // Тема: Класи TcpListener, TcpClient 

            Thread t1 = new Thread(CreateTcpClientAsync);
            Thread t2 = new Thread(CreateTcpListenerAsync);

            t1.Start();
            t2.Start();

            Thread.Sleep(2000);

            Thread t3 = new Thread(CreateTcpClient);
            Thread t4 = new Thread(CreateTcpListener);

            t3.Start();
            t4.Start();
            t3.Join();
            t4.Join();

            Thread.Sleep(2000);

        }
    }
}

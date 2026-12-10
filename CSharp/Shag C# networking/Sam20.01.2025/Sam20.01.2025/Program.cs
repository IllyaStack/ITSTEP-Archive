using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Sam20._01._2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task.Run(() => StartServer());
            StartClient();
        }

        static void StartServer()
        {
            TcpListener listener = new TcpListener(IPAddress.Loopback, 13000);
            listener.Start();
            Console.WriteLine("Сервер запущено...");

            while (true)
            {
                using (TcpClient client = listener.AcceptTcpClient())
                using (NetworkStream stream = client.GetStream())
                {
                    Random random = new Random();
                    int randomNumber = random.Next(1, 101);
                    Console.WriteLine($"Сервер згенерував число: {randomNumber}");
                    byte[] data = BitConverter.GetBytes(randomNumber);
                    stream.Write(data, 0, data.Length);
                }
            }
        }

        static void StartClient()
        {
            using (TcpClient client = new TcpClient("localhost", 13000))
            using (NetworkStream stream = client.GetStream())
            {
                byte[] buffer = new byte[1024]; 
                stream.Read(buffer, 0, buffer.Length);
                int receivedNumber = BitConverter.ToInt32(buffer, 0);
                Console.WriteLine($"Клієнт отримав число: {receivedNumber}");
                int sumOfDigits = CalculateSumOfDigits(receivedNumber);
                Console.WriteLine($"Сума цифр числа: {sumOfDigits}");
            }
        }

        static int CalculateSumOfDigits(int number)
        {
            int sum = 0;
            while (number > 0)
            {
                sum += number % 10;
                number /= 10;
            }
            return sum;
        }
    }
}

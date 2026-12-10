using System.Net;
using static System.Console;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Тема: Спільні служби. Центр IANA 

            // Internet Assigned Numbers Authority - визначає номери портів
            // для спільних служб.
            // Наприклад, для сервісів типу www (TCP, UDP) призначається порт 80.
            // Ці сервіси є спільними.
            // Номери портів можна назначати власні у межах від 1024 до 65535.

            // Приклад об'єднання IP-адреси з номером порту 11000.
            IPHostEntry host = new IPHostEntry();
            IPAddress iPAddress = host.AddressList[0];
            IPEndPoint iPEndPoint = new IPEndPoint(iPAddress, 11_000);

            // Після цього як визначено адресу віддаленого пристрою
            // та вибрано порт для підключення, додаток може встановити
            // підключити до віддаленого пристрою.



        }
    }
}

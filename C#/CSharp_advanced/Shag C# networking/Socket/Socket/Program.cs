using static System.Console;
using System.Net.Sockets;
using System.Net;
using System.Text;

namespace Socket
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

        }
    }
}

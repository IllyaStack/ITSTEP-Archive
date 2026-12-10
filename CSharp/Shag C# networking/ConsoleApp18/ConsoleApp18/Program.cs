using System.Net;
using System.Text;
using System.Net.Http.Json;

using static System.Console;

namespace ConsoleApp18
{
    internal class Program
    {   

        static void ShowLastModifiedTime(string uri)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            WriteLine("Last modification: " + response.LastModified);
            response.Close();
        }

        static void Main(string[] args)
        {
            // Приклад визначення останнього часу оновлення(подання запиту нами на сторінку) сторінки
            ShowLastModifiedTime("https://www.itstep.org");
        }
    }
}

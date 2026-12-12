using System.Net;
using System.Text;
using System.Net.Http.Json;

using static System.Console;

namespace ConsoleApp19
{
    internal class Program
    {

        // Знайти посилання у рядку вмісту
        static string FindLink(string htmlstr, ref int startloc)
        {
            int i;
            int start, end;
            string uri = null;
            i = htmlstr.IndexOf("href=\"http", startloc,
                                  StringComparison.OrdinalIgnoreCase);
            if (i != -1)
            {
                start = htmlstr.IndexOf('"', i) + 1;
                end = htmlstr.IndexOf('"', start);
                uri = htmlstr.Substring(start, end - start);
                startloc = end;
            }
            return uri;
        }

        static void Main(string[] args)
        {
            // Приклад написання пошукового робота
            // Пошуковий робот - це програма, яка послідовно переходить
            // від одного посилання на мережний ресурс до іншого посилання.
            // Пошукові роботи використовуються в пошукових механізмах
            // для каталогізації вмісту.

            // Спрощений варіант програми ми будемо писати сьогодні.

            // Програма виводить тільки ті сторінки, на які є посилання з
            // заданої сторінки

            // Додаткові змінні
            string link = null;
            string str;
            string answer;
            int curloc; // поточне положення у відповіді

            string uristr = "http://www.itstep.org";
            HttpWebResponse response = null;

            try
            {
                do
                {
                    // Код пошуку uri адрес
                    // Перейти за посиланням
                    WriteLine("Link to " + uristr);

                    // Cтворити об'єкт запиту типу WevRequest
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uristr);

                    // Заборонити подальше використання цього uri
                    response = (HttpWebResponse)request.GetResponse();

                    // На основі відповіді response отримати потік
                    Stream istrm = response.GetResponseStream();

                    // Взяти потік в оболонку класу StreamReader(istrm);
                    StreamReader reader = new StreamReader(istrm); 

                    // Прочитати всю сторінку (HTML-текст)
                    str = reader.ReadToEnd();

                    // Пропустити вивід
                    // WriteLine(str);

                    // Пошук наступної адреси на даній сторінці 
                    curloc = 0;

                    do
                    {
                        // Пошук наступного URI (адреси) для переходу за посиланням
                        link = FindLink(str, ref curloc); // link = "http://www.itstep.org/slovakia" or null

                        // Перевірка, чи знайдено посилання в HTML тексті str
                        if (link == null)
                            break;

                        // Вивести на екран знайдене посилання (адресу Link)
                        WriteLine("=> " + link);
                    } while (true);
                } while (uristr != null);
            }
            catch (WebException ex)
            {
                WriteLine("Network error: " + ex.Message + 
                    "\nCode type: " + ex.Status);
            }
            catch (ProtocolViolationException ex)
            {
                WriteLine("Protocol error: " + ex.Message);
            }
            catch (UriFormatException ex)
            {
                WriteLine("Format URI error: " + ex.Message);
            }
            catch (NotSupportedException ex)
            {
                WriteLine("Unexisting error: " + ex.Message);
            }
            catch (IOException ex)
            {
                WriteLine("Entry/Extry error: " + ex.Message);
            }
            finally
            {
                if (response != null) 
                    response.Close();
            }
        }
    }
}
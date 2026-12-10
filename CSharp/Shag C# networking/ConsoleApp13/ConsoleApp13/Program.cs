using System;
using System.Text;
using System.Net.Sockets;
using System.Threading;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using static System.Console;

namespace ConsoleApp13
{
    // Структура об'єктів JSON:
    // [
    //      {
    //        "userId": 1,
    //        "id": 3,
    //        "title": "fugiat veniam minus",
    //        "completed": false
    //      }
    // ]

    // Створюємо клас, що відповідає даним, які отримаються з сервера
    public record class Todo(
        int? UserId = null,
        int? Id = null,
        string? Title = null,
        bool? Completed = null
    );

    class Program
    {
        // Створити Http-клієнт
        private static HttpClient sharedClient = new()
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
        };

        // Статичний метод, який отримує відгук з адреси, яка задана в BaseAddress

        // Запит GET

        static async Task GetAsync(HttpClient httpClient)
        {
            // 1. Виконати запит GET 
            using HttpResponseMessage response = await httpClient.GetAsync("todos/3");

            // 2. Записати (вивести) відомості про запит в консоль
            if (response != null)
            {
                var request = response.RequestMessage;
                WriteLine($"{request?.Method}");
                WriteLine($"{request?.RequestUri}");
                WriteLine($"{request?.Version}");


                // 3. Зчитати текст відповіді у вигляді рядка
                var jsonResponse = await response.Content.ReadAsStringAsync();
                    
                // 4. Вивести на консоль рядок
                WriteLine(jsonResponse);

                // 5. Вивести результат запиту
                WriteLine("Status Code: " + response.StatusCode.ToString());
                WriteLine("Status Code: {0}", (int)response.StatusCode);

                WriteLine("\n\n");
            }
        }

        // Запит GET FROM JSON
        // Кінцева точка: 
        // https://jsonplaceholder.typicode.com/todos/3

        // Головна сторінка сайту:
        // https://jsonplaceholder.typicode.com
        // /todos/ - підпапка на головній сторінці
        // 3 - параметр, який конвертується в запит id=3

        static async Task GetFromJsonAsync(HttpClient httpClient)
        {
            // Виконати запиь GET для https://jsonplaceholder.typicode.com/todos?userId=1&completed=false
            // Цей рядок містить критерії фільтрації для запиту.
            // Якщо запит успішний, то відповідь буде десеріалізована (отримана, прочитана).
            // У адресному рядку веб-браузера параметри відділяються символом &,
            // і символ ? починає перелік параметрів.
            // У даному випадку деякий метод на сервері отримує 2 параметри:
            // - userId - має значення 1
            // - completed - має значення false

            // Браузер (home) <-> адерсний рядок <-> сервер

            var todos =
                await httpClient.GetFromJsonAsync<List<Todo>>("todos?userId=1&completed=false");

            // Рядок запиту
            string request = 
                @"GET https://jsonplaceholder.typicode.com/todos?userId=1&completed=false HTTP/1.1";
        
            // Метод підстановки  ForEach()
            WriteLine(request);

            // Метод повинен відповідати делегату Action 
            // public delagete void Action();
            todos?.ForEach(WriteLine);
            WriteLine();

            WriteLine("\n\n");
        }

        static void Main(string[] args)
        {
            /*
            // З доп. прот. HTTP (гіпертекстова передача) виконуються запити
            // ресурсів з веб-серверу.
            // У .Net є клас System.Net.Http.HttpClient

            // Цей клас дає можливість відправляти HTTP-запити та отримувати
            // HTTP-відповіді від ресурсу.

            // GET ...  <- прочитати інф-ю з веб-ресурсу за протоколом HTTP
            // POST ... <- відправити на веб-ресурс дані за протоколом HTTP
            // ...

            // Ресурс визначається т.з. URI (Uniform Resource Identifier - уніфікований
            //                               ідентифікатор ресурсу).

            // Для тестування ми будемо використовувати тестовий ресурс (безкоштовний)
            // який має адресу https://jsonplaceholder.typicode.com - безкоштовний
            // підробний API для тестування

            // Цей ресурс є кінцевою точкою. 
            // Як правило, кінцеві точки HTTP повертають дані нотації об'єктів JavaScript.
            // Фактично, JSON - це є текстовий формат обміну даними, оснований на JavaScript.

            // Екземпляри HttpClient можна створювати за допомогою 2-х підходів:
            // - використання конструктора, в якому використ. властивість BaseAddress;
            // - підхід з використанням шаблону фабрики, який дозволяє налаштувати будь-яку
            //   к-сть клієнтів і використ. їх в якості служби.

            // Ініціалізація внутр. поля BaseAddress
            // BaseAddress = new Uri("https://myaddress.com");

            // Як створити HTTP-запит?
            // Для виконання відповідного HTTP-запиту викликається відповідний метод API.
            // Так, наприклад, для методу GET може бути викликаний один з методів API:
            // - HttpClient.GetAsync()
            // - HttpClient.GetByteArrayAsync()
            // - HttpClient.GetStreamAsync()
            // - HttpClient.GetStringAsync()

            // Для методу POST може викликатись 
            // - HttpClient.PostAsync()

            // Для інших методів може викликатись:
            // - HttpClient.PutAsync()    -> PUT
            // - HttpClient.PatchAsync()  -> PATCH
            // - HttpClient.DeleteAsyn()  -> DELETE
            // - HttpClient.SentAsync()

            // -----------------------------------------------------------
            // Вміст HTTP -> Клас HttpContent
            // Для представлення тексту сутності HTTP та відповідних заголовків
            // вмісту використовується клас HttpContent.
            // З допомогою цього класу можна задати текст запиту в методах 
            // POST, PUT, PATCH.
            // Є різними підтипи цього класу:
            // ByteArrayContent, FormUrlEncodeContent, JsonContent, StringContent, ...
            // Вміст цих класів є т.з. вмістом MIME.

            // MIME (Multipurpose Internet Mail Extensions) - медіа тип є стандартом,
            // який описує природу та формат документу файлу чи набору байт.
            // Це є стандарт, який визначений в специфікації RFC 6838.
            // ------------------------------------------------------------

            // Запит HTTP GET
            // Цей запит використ. для отримання даних з ресурсу.
            // Для того, щоб виконати цей запит з врах. URI використ. метод
            // Http.GetAsync().
            */
            // Викликати метод GET за адресою sharedClient
            GetAsync(sharedClient).Wait();
            GetFromJsonAsync(sharedClient).Wait();



        }
    }
}

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

using System.Net.Http;
using System.Text.Json;
using System.Net.Http.Json;


namespace ConsoleApp15
{
    public record class Todo(
        int? UserId = null,
        int? Id = null,
        string? Title = null,
        bool? Completed = null
        );


    class Program
    {
        // Статичний метод, що відправляє запит на сервер та отримує відповідь
        static async Task PostAsJsonAsyn()
        {
            Console.WriteLine("Post JSON: ");

            // 1. Створити екземпляр HttpClient
            HttpClient httpClient = new HttpClient();

            // 2. Створити адресу сервера
            httpClient.BaseAddress = new Uri("http://jsonplaceholder.typicode.com/todos");

            // 3. Створити екземпляр у форматі класу Todo 
            Todo todoPost = new Todo(UserId: 9, Id: 105, Title: "Some text", Completed: false);

            // 4. Серіалізувати об'єкт todoPost у формат JSON і відправити
            //    POST-запит за адресою http://jsonplaceholder.typicode.com/todos
            using HttpResponseMessage response =
                await httpClient.PostAsJsonAsync("", todoPost);

            // 5. Забезпечити (гарантувати) безпечність відповіді,
            //    тут записуються відомості у консоль
            response.EnsureSuccessStatusCode();

            // 6. Десеріалізувати відповідь у змінну todoResponse
            var todoResponse = await response.Content.ReadAsStringAsync();

            // 7. Вивести відповідь на консоль
            Console.WriteLine(todoResponse);
        }


        static void Main(string[] args)
        {
            // Тема: Протокол HTTP. Запит POST у форматі JSON

            // З допомогою нотаток JSON можна здійснювати автоматичну серіалізацію
            // аргументів запиту та десеріалізацію відповідей у строго типізовані JSON-об'єкти.
            // Для цього у .Net є метод PostAsJsonAsync(). Цей метод входить у пакет NuGet,
            // підключається
            // PM > NuGet\Install-Package System.Net.Http.Json -Version 9.0.0

            // Для того, щоб використовувати POST-запит JSON, потрібно створити клас, що відповідає
            // даним на сервері.

            // Маємо ту саму адресу: https://jsonplaceholder.typicode.com/todos

            PostAsJsonAsyn().Wait();

        }
    }
}

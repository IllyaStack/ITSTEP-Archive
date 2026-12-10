using Dapper;
using Microsoft.Data.SqlClient;

namespace ConsoleApp6
{
    class Departments
    {
        public int Id { get; set; }

        public int Building { get; set; }
        public decimal Financing { get; set; }
        public int Floor { get; set; }
        public string Name { get; set; }
    }

    class Diseases
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public int Severity { get; set; }
    }

    class Doctors
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Phone { get; set; }
        public decimal Premium { get; set; }
        public decimal Salary { get; set; }
        public decimal Surname { get; set; }
    }

    class Examinations
    {
        public int Id { get; set; }

        public int DayOfWeek { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Name { get; set; }
        public TimeSpan StartTime { get; set; }
    }

    class Wards
    {
        public int Id { get; set; }
        public int Building { get; set; }
        public int Floor { get; set; }
        public string Name { get; set; }
    }

    internal class Program
    {

        static void ShowExaminations()
        {
            // 1. Отримати рядок з'єднання з базою даних
            string ConnectionString =
                @"Data Source=(localdb)\MSSQLLocalDb;Initial Catalog=Hospital12";

            // 2. Створити з'єднання з базою даних
            SqlConnection sqlConn = new SqlConnection(ConnectionString);

            // 3. Створити запит на мові SQL
            string sql = @"select * from Examinations";

            // 4. Виконати запит - використати метод Query
            var examinations = sqlConn.Query(sql);

            // 5. Відобразити результат
            foreach (var e in examinations)
            {
                Console.WriteLine("Id: {0}, DayOfWeek: {1}, StartTime: {2}, EndTime: {3}, Name: {4}",
                    e.Id, e.DayOfWeek, e.StartTime, e.EndTime, e.Name);
            }
        }

        static void Main(string[] args)
        {
            // Тема: Dapper

            // Практична робота № 5. 
            // 1. Створити додаток Console App .Net 8.0.
            // 2. Запустити скріпт, створити БД 
            // 3. Встановити пакети NuGet:
            //    - Microsoft.EntityFrameworkCore.SqlServer
            //    - Microsoft.EntityFrameworkCore.Tools
            // 4. Встановити Dapper:
            //    у PMC набрати
            //    Install-Package Dapper
            // 5. Створити класи, які відповідають схемі бази даних
            //    У нас буде 5 класів:
            //    - Departments
            //    - Diseases
            //    - Doctors
            //    - Examinations
            //    - Wards

            ShowExaminations();

        }
    }
}
using System;
using static System.Console;

namespace ConsoleApp6
{

    class DisposeExample : IDisposable
    {
        private bool isDisposed = false;

        private void cleaning(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                    WriteLine("Звільнення керованих ресурсів.");
                WriteLine("Звільнення некерованих ресурсівю");
            }
            isDisposed = true;
        }

        public void Dispose()
        {
            cleaning(true);

            GC.SuppressFinalize(this);

        }

        ~DisposeExample()
        {
            cleaning(false);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            /* Тема: Універсальний шаблон очищення ресурсів Microsoft.
            
            
            
            */

        }
    }
}
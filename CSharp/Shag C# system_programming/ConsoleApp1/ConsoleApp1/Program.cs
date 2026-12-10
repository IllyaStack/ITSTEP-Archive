using System.Diagnostics;
using static System.Console;

namespace ConsoleApp1
{
    internal class Program
    {
        static void ListProcesses()
        {
            Console.WriteLine("Processes list:");
            Process[] processes = Process.GetProcesses();
            WriteLine("{0, -30} - {1,-10}", "Process name", "Pid:");
            foreach (Process process in processes)
            {
                WriteLine("{0, -30} - {1,-10}", process.ProcessName, process.Id);
            }
            WriteLine("----------------------------");
            WriteLine("count processes = " + processes.Length);
        }
        static void RunCalculator()
        {
            Process process = new Process();
            process.StartInfo = new System.Diagnostics.ProcessStartInfo("calc.exe");
            if (process.Start())
            {
                WriteLine("Calculator is running.");
            }
            else
            {
                WriteLine("Error.");
            }
            process.Close();
        }

        static void Main(string[] args)
        {
            RunCalculator();
        }
    }
}

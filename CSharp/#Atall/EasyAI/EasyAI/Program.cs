using System;
using System.Collections.Generic;

namespace EasyAI
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> knowledgeBase = new Dictionary<string, string>();

            Console.WriteLine("Hello, I'm your learning AI. Ask me questions or type 'exit' to quit.");

            while (true)
            {
                Console.Write("You: ");
                string input = Console.ReadLine().ToLower();

                if (input == "exit")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                if (knowledgeBase.ContainsKey(input))
                {
                    Console.WriteLine("AI: " + knowledgeBase[input]);
                }
                else
                {
                    Console.WriteLine("AI: I don't know the answer to that. Would you like to teach me?");
                    Console.Write("You: ");
                    string response = Console.ReadLine();
                    knowledgeBase[input] = response; // Learn the new response
                    Console.WriteLine("AI: Thanks! I'll remember that.");
                }
            }
        }
    }

}

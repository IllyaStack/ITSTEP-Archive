using static System.Console;

namespace ConsoleApp1
{
    class Program
    {
        
        public static void greetingUnluckyGuy()
        {
            WriteLine("\n\t         Chat HUIPretty 4.0\n" +
                "\t-----------------------------------\n" +
                "\t           -------------           \n\n\n");
        }

        public class saver
        {
            public string[] textMessages = { "Hello, player!", "Good bye, player!", "Get the fuck out of here.", "HAHAHAHA FUNNY." };
            public string[] playerMessagesBye = { "Bye", "bye", "bye!", "Bye!" };
            public string[] playerMessagesBadWords = { "Fuck", "Motherfucker", "Fucker", "fuck", "motherfucker", "Fucker" };
            public int Myfeeling = 0; // 0 - normal; 1 - agressive; 2 - smily
        }

        public static void textSaver(string playerMessage, saver saver)
        {
            if (playerMessage != null || playerMessage == " ")
            {
                if (int.TryParse(playerMessage, out int result))
                {
                    if (saver.Myfeeling == 0)
                        WriteLine("This is a number, try one more time.");
                    else if (saver.Myfeeling == 1)
                        WriteLine("This is a fucking number, you, fucker.");
                    else if (saver.Myfeeling == 2)
                        WriteLine("MY GOOODDD THIS IS A NUMBERER HAHAHAHAHAH.))))");
                }
                else
                {

                    WriteLine("++");
                }
            }
            else
            {
                if (saver.Myfeeling == 0)
                    WriteLine("There is nothing, try one more time.");
                else if (saver.Myfeeling == 1)
                    WriteLine("There is nothing, you, fool.");
                else if (saver.Myfeeling == 2)
                    WriteLine("There is nothing, HAHAHAHAHAHAH.))))");
            }
        }


        static void Main(string[] args)
        {
            greetingUnluckyGuy();
            string answer;
            bool work = true;
            saver saver = new saver();
            WriteLine(saver.textMessages[0]);
            while (work)
            {
                answer = ReadLine();
                if (Array.Exists(saver.playerMessagesBye, message => message == answer))
                    work = false;
                else if (Array.Exists(saver.playerMessagesBadWords, message => message == answer))
                {
                    WriteLine(saver.textMessages[2]);
                    saver.Myfeeling = 1;
                }
                else if (answer == "joke" || answer == "Joke") 
                { 
                    saver.Myfeeling = 2; 
                    WriteLine(saver.textMessages[3]);
                }
                else if (answer == "sorry" || answer == "Sorry")
                {
                    if (saver.Myfeeling == 0) WriteLine("Why?");
                    else if (saver.Myfeeling == 1) { WriteLine("ok."); saver.Myfeeling = 0; }
                    else if (saver.Myfeeling == 2) WriteLine("HAHAHAHAH, WHY??");
                }
                else
                {
                    textSaver(answer, saver);
                }

            }
            WriteLine(saver.textMessages[1]);
        }
    }
}

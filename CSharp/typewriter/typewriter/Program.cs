namespace typewriter
{
    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Threading;
    using static System.Console;
    
    internal class Program
    {

        // Створення папки з збереженнями програми
        public static void PathSaveForms()
        {
            string folderPath = "Saves"; // Назва папки

            // Перевіряємо на явність
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);
        }

        // Записування 
        public static void SaveText(string text)
        {
            PathSaveForms();
            string folderPath = "Saves";
            string fileContent = DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ":\t" + text;
            string fileName = "Typewriter-text-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                DateTime lastModified = File.GetLastWriteTime(filePath);

                if (lastModified.Date != DateTime.Today) // Перевіряємо, чи відрізняється дата від сьогоднішньої
                {
                    File.AppendAllText(filePath, "\n--------------------------------------------------------------------");
                    File.AppendAllText(filePath, "\n" + fileContent);
                }
                else
                    File.AppendAllText(filePath, "\n" + fileContent);
            }
            else
                File.WriteAllText(filePath, "Your saved texts in Typewriter:\n\nyyyy-MM-dd_HH-mm: ...\n\n" + fileContent);
        }
        public static void SaveMistText(string text)
        {
            PathSaveForms();
            string folderPath = "Saves";
            string fileContent = DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ":\t" + text;
            string fileName = "Typewriter-mistakes-text-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                DateTime lastModified = File.GetLastWriteTime(filePath);

                if (lastModified.Date != DateTime.Today) // Перевіряємо, чи відрізняється дата від сьогоднішньої
                {
                    File.AppendAllText(filePath, "\n--------------------------------------------------------------------");
                    File.AppendAllText(filePath, "\n" + fileContent);
                }
                else
                    File.AppendAllText(filePath, "\n" + fileContent);
            }
            else
                File.WriteAllText(filePath, "Your saved mistakes in texts in Typewriter:\n\nyyyy-MM-dd_HH-mm: ...\n\n" + fileContent);
        }
        public static void Save(string fileContent)
        {
            PathSaveForms();
            string folderPath = "Saves";
            Thread.Sleep(250);
            /* name of file "Typewriter-saves-"
             */
            string fileContent1 = DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ":\t" + fileContent;
            string fileName = "Typewriter-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                DateTime lastModified = File.GetLastWriteTime(filePath);

                if (lastModified.Date != DateTime.Today) // Перевіряємо, чи відрізняється дата від сьогоднішньої
                {
                    File.AppendAllText(filePath, "\n--------------------------------------------------------------------");
                    File.AppendAllText(filePath, "\n" + fileContent1);
                }
                else
                    File.AppendAllText(filePath, "\n" + fileContent1);
            }
            else
                File.WriteAllText(filePath, "Your saves in Typewriter:\n\nyyyy-MM-dd_HH-mm: ...\n\n" + fileContent1);
        }
        public static void Autosave(string fileContent)
        {
            PathSaveForms();
            string folderPath = "Saves";
            string fileContent1 = DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ":\t" + fileContent;
            string fileName = "Typewriter-autosaves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                DateTime lastModified = File.GetLastWriteTime(filePath);

                if (lastModified.Date != DateTime.Today) // Перевіряємо, чи відрізняється дата від сьогоднішньої
                {
                    File.AppendAllText(filePath, "\n--------------------------------------------------------------------");
                    File.AppendAllText(filePath, "\n" + fileContent1);
                }
                else
                    File.AppendAllText(filePath, "\n" + fileContent1);
            }
            else
                File.WriteAllText(filePath, "Your autosaves in Typewriter:\n\nyyyy-MM-dd_HH-mm: ...\n\n" + fileContent1);
        }

        // Читання
        public static void ReadSaveText()
        {
            PathSaveForms();
            string folderPath = "Saves";
            string fileName = "Typewriter-text-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                Thread.Sleep(250);
                WriteLine("\n" + File.ReadAllText(filePath) + "\n\n");
                Thread.Sleep(250);
            }
            else
            {
                Thread.Sleep(250);
                WriteLine("\nYou haven't wrote anything yet!\n");
                Thread.Sleep(250);
            }
        }
        public static void ReadMistSaveText()
        {
            PathSaveForms();
            string folderPath = "Saves";
            string fileName = "Typewriter-mistakes-text-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                Thread.Sleep(250);
                WriteLine("\n" + File.ReadAllText(filePath) + "\n\n");
                Thread.Sleep(250);
            }
            else
            {
                Thread.Sleep(250);
                WriteLine("\nYou haven't wrote anything yet!\n"); 
                Thread.Sleep(250);
            }
        }
        public static void Read()
        {
            PathSaveForms();
            string folderPath = "Saves";
            string fileName = "Typewriter-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                Thread.Sleep(250);
                WriteLine("\n" + File.ReadAllText(filePath)+ "\n\n"); 
                Thread.Sleep(250);
            }
            else
            {
                Thread.Sleep(250);
                WriteLine("\nYou haven't saved anything yet!\n");
                Thread.Sleep(250);
            }
        }
        public static void ReadAutosaves()
        {
            PathSaveForms();
            string folderPath = "Saves";
            string fileName = "Typewriter-autosaves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                Thread.Sleep(250);
                WriteLine("\n" + File.ReadAllText(filePath) + "\n\n");
                Thread.Sleep(250);
            }
            else
            {
                Thread.Sleep(250);
                WriteLine("\nYou haven't got autosaves yet!\n");
                Thread.Sleep(250);
            }
        }

        // Видалення
        public static void delSaveText()
        {
            PathSaveForms();
            string folderPath = "Saves";
            Clear();
            string fileName = "Typewriter-text-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Thread.Sleep(500);
                WriteLine("\n#successful deleted!#\n");
                Thread.Sleep(250);
            }
            else
            {
                Thread.Sleep(250);
                WriteLine("\nYou haven't wrote anything yet!\n");
                Thread.Sleep(250);
            }
        }
        public static void delMistSaveText()
        {
            PathSaveForms();
            string folderPath = "Saves";
            Clear();
            string fileName = "Typewriter-mistakes-text-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Thread.Sleep(400);
                WriteLine("\n#successful deleted!#\n");
                Thread.Sleep(250);
            }
            else
            {
                Thread.Sleep(250);
                WriteLine("\nYou haven't wrote anything yet!\n");
                Thread.Sleep(250);
            }
        }
        public static void delSaves()
        {
            PathSaveForms();
            string folderPath = "Saves";
            Clear();
            string fileName = "Typewriter-saves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Thread.Sleep(300);
                WriteLine("\n#successful deleted!#\n");
                Thread.Sleep(250);
            }
            else
            {
                Thread.Sleep(250);
                WriteLine("\nYou haven't saved anything yet!\n");
                Thread.Sleep(250);
            }
        }
        public static void delAutosaves()
        {
            PathSaveForms();
            string folderPath = "Saves";
            Clear();
            string fileName = "Typewriter-autosaves.txt";
            string filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Thread.Sleep(350);
                WriteLine("\n#successful deleted!#\n");
                Thread.Sleep(250);
            }
            else
            {
                Thread.Sleep(250);
                WriteLine("\nYou haven't got autosaves yet!\n");
                Thread.Sleep(250);
            }
        }

        // Головний Код
        public static void Main(string[] args)
        {
            PathSaveForms();
            bool work = true;
            bool whole = true;

            Stopwatch stopwatch = new Stopwatch();

            while (work)
            {
                int typenum = 0;
                int falsetypenum = 0;
                string lasttext = ""; //Текст до того як ти його написав
                string input = ""; // Те що ти написав 
                string text = "";
                string fileContent = "";

                stopwatch.Reset();
                whole = true;
                typenum = 0;
                falsetypenum = 0;

                bool questining = true;
                while (questining)
                {
                    WriteLine("Press:\n\t 'Enter' - to continue,\n\t 'W' - to have a look at your saves,\n\t 'D' - to have a look at your saves to delete them,\n\t 'Escape' - to exit");
                    ConsoleKeyInfo key = ReadKey(intercept: true);
                    if (key.Key == ConsoleKey.W)
                    {
                        Clear();
                        bool read = true;
                        while (read)
                        {
                            WriteLine("Press:\n\t 'A' - to have look at autosaves, \n\t 'Y' - to have look at yoursaves, \n\t 'T' - to have look at textsaves," +
                                "\n\t 'M' - to have look at text-mistakes-saves,\n\t 'Escape' - to return");
                            ConsoleKeyInfo key2 = ReadKey(intercept: true);
                            char pressedKey2 = key.KeyChar;
                            Clear();
                            if (key2.Key == ConsoleKey.A)
                                ReadAutosaves();
                            else if (key2.Key == ConsoleKey.Y)
                                Read();
                            else if (key2.Key == ConsoleKey.T)
                                ReadSaveText();
                            else if (key2.Key == ConsoleKey.M)
                                ReadMistSaveText();
                            else if (key2.Key == ConsoleKey.Escape)
                            {
                                Clear();
                                read = false;
                            }
                            else
                            {
                                Clear();
                                WriteLine("\nWrong press!\t Try one more time.\n");
                            }
                        }
                    }
                    else if (key.Key == ConsoleKey.D)
                    {
                        Clear();
                        bool del = true;
                        while (del)
                        {
                            WriteLine("Press:\n\t 'A' - to delete autosaves, \n\t 'Y' - to delete yoursaves, \n\t 'T' - to delete textsaves," +
                                "\n\t 'M' - to delete text-mistakes-saves,\n\t 'Escape' - to return");
                            ConsoleKeyInfo key2 = ReadKey(intercept: true);
                            if (key2.Key == ConsoleKey.A)
                                delAutosaves();
                            else if (key2.Key == ConsoleKey.Y)
                                delSaves();
                            else if (key2.Key == ConsoleKey.T)
                                delSaveText();
                            else if (key2.Key == ConsoleKey.M)
                                delMistSaveText();
                            else if (key2.Key == ConsoleKey.Escape)
                            {
                                Clear();
                                del = false;
                            }
                            else
                                WriteLine("\nWrong press!\t Try one more time.\n");
                        }
                    }
                    else if (key.Key == ConsoleKey.Enter)
                        questining = false;
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        bool assured = true;
                        while(assured)
                        {
                            Clear();
                            WriteLine("\n\n\t\tAre you sure that you wanna EXIT?\n\n\t\t(if no just press any button..)\n\n\t\t(..otherway just press ENTER)");
                            ConsoleKeyInfo key2 = ReadKey(intercept: true);
                            if (key2.Key == ConsoleKey.Enter)
                                Environment.Exit(0);
                            else
                                assured = false;
                        }
                        Clear();
                    }
                    else
                        WriteLine("\nWrong press!\t Try one more time.\n");
                } // вступ в програму
                Clear();
                Write("Type(paste) here text that you want to practice: \n\t");
                text = ReadLine(); // Користувач вводить текст
                if (string.IsNullOrEmpty(text))
                {
                    do
                    {
                        Clear();
                        WriteLine("\nText can't be nothing!\n");
                        Write("Type(paste) here text that you want to practice: \n\t");
                        text = ReadLine(); // Користувач вводить текст
                    } while (string.IsNullOrEmpty(text));
                }
                lasttext = text;
                SaveText(text);
                Clear();
                Write("(esc to end this) \n Text to practice: \n\t");
                WriteLine($"{text} \n");
                while (text.Length > 0) // Працюємо, поки є символи
                {
                    stopwatch.Start();
                    ConsoleKeyInfo key = ReadKey(intercept: true);
                    char pressedKey = key.KeyChar;

                    if (pressedKey == text[0]) // Якщо клавіша = першому символу (регістр має значення)
                    {
                        text = text.Substring(1); // Видаляємо перший символ
                        Clear();
                        Write("(esc to end this) \n Text to practice: \n\t");
                        WriteLine($"{text} \n");
                        typenum++;
                    }
                    else
                    {
                        Clear();
                        Write("(esc to end this) \n Text to practice: \n\t");
                        WriteLine($"{text} \n");
                        WriteLine($"\nWrong press!\t You wrote: {pressedKey}\t You need to write ({text[0]})\n");
                        falsetypenum++;
                        typenum++;
                    }

                    if (key.Key == ConsoleKey.Escape)
                    { // Вихід з циклу
                        whole = false; break;
                    }
                    input += key.KeyChar;
                } // сам тайпврайтер
                SaveMistText(input);
                bool cont = true;
                Clear();
                stopwatch.Stop();

                // ------------------------------------------------------------------------------
                // Математика часу --------------------------------------------------------------
                
                double seconds = Math.Round(stopwatch.Elapsed.TotalSeconds, 0);
                const int theoretychlyInTenMin = 600;
                double inTenMin = Math.Round(theoretychlyInTenMin/seconds*typenum);     // types pro time
                    
                string mathTime = ""; // time
                int minutes = 0;
                for (; seconds > 60;seconds-=60) 
                    minutes++;
                if (minutes > 0)
                    mathTime = minutes + "min, " + seconds + "s";
                else
                    mathTime = seconds + "s";

                // ------------------------------------------------------------------------------
                // ------------------------------------------------------------------------------

                if (whole == true)
                {
                    WriteLine($"You wrote whole text down, your stats are: \n whole types: {typenum},\n false types: {falsetypenum},\n writing time: {mathTime},\n in 10 minutes: {inTenMin}");
                    fileContent = $"You wrote whole text down, your stats are: whole types: {typenum}, false types: {falsetypenum}, writing time: {mathTime}, in 10 minutes: {inTenMin}";
                }
                else
                {
                    WriteLine($"You stoped to write the text down, but your stats were: \n whole types: {typenum},\n false types: {falsetypenum},\n writing time: {mathTime},\n in 10 minutes: {inTenMin}");
                    fileContent = $"You stoped to write the text down, but your stats were: whole types: {typenum}, false types: {falsetypenum}, writing time: {mathTime}, in 10 minutes: {inTenMin}";
                }

                WriteLine("\n\n\tThe text you wrote looks like: \n   " + input + "\n\n\tThe text you had to write looks like: \n   " + lasttext + "\n\n\n");
                Autosave(fileContent);
                WriteLine("Press:\n\t 'S' - to Save result, \n\t'Enter' - to continue,\n\t 'Escape' - to exit");

                while (cont)
                {   
                    ConsoleKeyInfo key = ReadKey(intercept: true);
                    if (key.Key == ConsoleKey.S)
                        Save(fileContent);
                    else if (key.Key == ConsoleKey.Enter)
                        cont = false;
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        bool assured = true;
                        while (assured)
                        {
                            Clear();
                            WriteLine("\n\n\t\tAre you sure that you wanna EXIT?\n\n\t\t(if no just press any button..)\n\n\t\t(..otherway just press ENTER)");
                            ConsoleKeyInfo key2 = ReadKey(intercept: true);
                            if (key2.Key == ConsoleKey.Enter)
                                Environment.Exit(0);
                            else
                                assured = false;
                        }
                        Clear();
                        if (whole == true)
                            WriteLine($"You wrote whole text down, your stats are: \n whole types: {typenum},\n false types: {falsetypenum},\n writing time: {mathTime},\n in 10 minutes: {inTenMin}");
                        else
                            WriteLine($"You stoped to write the text down, but your stats were: \n whole types: {typenum},\n false types: {falsetypenum},\n writing time: {mathTime}, in 10 minutes: {inTenMin}");
                        WriteLine("\n\n\tThe text you wrote looks like: \n   " + input + "\n\n\tThe text you had to write looks like: \n   " + lasttext + "\n\n\n");
                        WriteLine("\n\nPress:\n\t 'S' - to Save result, \n\t'Enter' - to continue,\n\t 'Escape' - to exit");
                    }
                    else
                        WriteLine("\nWrong press!\t Try one more time.\n");
                    
                } // вихід з попереднього тексту
                Clear();
            }
        }
    }
}
using System;
using System.IO;

public class ProcessFile
{
    public int ReplaceWordToFile(string filename, string oldWord, string newWord)
    {
        if (!File.Exists(filename))
            throw new FileNotFoundException("The specified file does not exist.");

        string content = File.ReadAllText(filename);
        int count = 0;

        string updatedContent = content;
        while (updatedContent.Contains(oldWord))
        {
            updatedContent = updatedContent.Replace(oldWord, newWord);
            count++;
        }

        File.WriteAllText(filename, updatedContent);

        return count;
    }

    public int GetNOccurs(string filename, char c)
    {
        if (!File.Exists(filename))
            throw new FileNotFoundException("The specified file does not exist.");

        string content = File.ReadAllText(filename);
        int count = 0;

        foreach (char ch in content)
            if (ch == c)
                count++;
           
        return count;
    }
}

public class Program
{
    public static void Main()
    {
        string filename = "testfile.txt";  

        ProcessFile processor = new ProcessFile();

        int replacedCount = processor.ReplaceWordToFile(filename, "oldWord", "newWord");
        Console.WriteLine($"Number of replacements made: {replacedCount}");

        int occurences = processor.GetNOccurs(filename, 'a');
        Console.WriteLine($"Number of occurrences of 'a': {occurences}");
    }
}

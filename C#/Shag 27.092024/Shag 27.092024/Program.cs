using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

[Serializable]
class Worker
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Position { get; set; }

    public Worker(string name, int age, string position)
    {
        Name = name;
        Age = age;
        Position = position;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Age: {Age}, Position: {Position}";
    }
}

class ArrayWorkers
{
    private List<Worker> AW;

    public ArrayWorkers()
    {
        AW = new List<Worker>();
    }

    public void Add(Worker w)
    {
        AW.Add(w);
    }

    public void Del(int index)
    {
        if (index >= 0 && index < AW.Count)
            AW.RemoveAt(index);
        else
            Console.WriteLine("Invalid index");
    }

    public void Print(string message)
    {
        Console.WriteLine(message);
        foreach (var worker in AW)
            Console.WriteLine(worker.ToString());
    }

    public void SaveToFileBin(string filename)
    {
        using (FileStream fs = new FileStream(filename, FileMode.OpenOrCreate))
        {
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, AW);
        }
    }

    public void ReadFromFileBin(string filename)
    {
        using (FileStream fs = new FileStream(filename, FileMode.Open))
        {
            BinaryFormatter bf = new BinaryFormatter();
            AW = (List<Worker>)bf.Deserialize(fs);
        }
    }

    public void SaveToFileTxt(string filename)
    {
        using (StreamWriter sw = new StreamWriter(filename))
        {
            foreach (var worker in AW)
                sw.WriteLine($"{worker.Name},{worker.Age},{worker.Position}");
        }
    }

    public void ReadFromFileTxt(string filename)
    {
        using (StreamReader sr = new StreamReader(filename))
        {
            string line;
            AW.Clear();
            while ((line = sr.ReadLine()) != null)
            {
                var data = line.Split(',');
                AW.Add(new Worker(data[0], int.Parse(data[1]), data[2]));
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        ArrayWorkers workers = new ArrayWorkers();

        workers.Add(new Worker("Ivanov", 30, "Engineer"));
        workers.Add(new Worker("Petrov", 25, "Manager"));
        workers.Add(new Worker("Sidorov", 40, "Director"));

        workers.Print("List of workers:");
        workers.SaveToFileTxt("workers.txt");
        workers.SaveToFileBin("workers.dat");

        Console.WriteLine("Reading from text file:");
        workers.ReadFromFileTxt("workers.txt");
        workers.Print("Workers loaded from text file:");

        Console.WriteLine("Reading from binary file:");
        workers.ReadFromFileBin("workers.dat");
        workers.Print("Workers loaded from binary file:");
    }
}

using System;
using System.Linq;

public class Enterprise
{
    public string Name { get; set; }
    public DateTime FoundationDate { get; set; }
    public int NWorkers { get; set; }

    public Enterprise(string name, DateTime foundationDate, int nWorkers)
    {
        Name = name;
        FoundationDate = foundationDate;
        NWorkers = nWorkers;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Foundation Date: {FoundationDate.ToShortDateString()}, Workers: {NWorkers}";
    }
}

public class ProcessEnterprise
{
    public string[] GetInfo(Enterprise[] enterprises)
    {
        return enterprises.Select(e => e.ToString()).ToArray();
    }

    public string[] GetCountWorkers(Enterprise[] enterprises)
    {
        return enterprises
               .Where(e => e.NWorkers > 100)
               .Select(e => e.Name)
               .ToArray();
    }
}

public class Program
{
    public static void Main()
    {
        Enterprise[] enterprises = new Enterprise[]
        {
            new Enterprise("Company A", new DateTime(1990, 5, 1), 150),
            new Enterprise("Company B", new DateTime(2000, 7, 10), 90),
            new Enterprise("Company C", new DateTime(1985, 3, 15), 300)
        };

        ProcessEnterprise processor = new ProcessEnterprise();

        string[] info = processor.GetInfo(enterprises);
        Console.WriteLine("Enterprise Information:");
        foreach (string line in info)
        {
            Console.WriteLine(line);
        }

        string[] bigCompanies = processor.GetCountWorkers(enterprises);
        Console.WriteLine("\nEnterprises with more than 100 workers:");
        foreach (string name in bigCompanies)
        {
            Console.WriteLine(name);
        }
    }
}

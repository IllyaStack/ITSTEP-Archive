using System;

public class Human
{
    private string surname;
    private string name;

    public Human(string name, string surname)
    {
        this.name = name;
        this.surname = surname;
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public string Surname
    {
        get { return surname; }
        set { surname = value; }
    }

    public virtual void Print()
    {
        Console.WriteLine($"Human: {Name} {Surname}");
    }
}

public class Worker : Human
{
    private DateTime employmentDate;
    private string position;

    public Worker(string name, string surname, DateTime employmentDate, string position)
        : base(name, surname) 
    {
        this.employmentDate = employmentDate;
        this.position = position;
    }

    public DateTime EmploymentDate
    {
        get { return employmentDate; }
        set { employmentDate = value; }
    }

    public string Position
    {
        get { return position; }
        set { position = value; }
    }

    public override void Print()
    {
        base.Print();  
        Console.WriteLine($"Position: {Position}, Employed since: {EmploymentDate.ToShortDateString()}");
    }
}

public class Manager : Worker
{
    private int numPeople;

    public Manager(string name, string surname, DateTime employmentDate, string position, int numPeople)
        : base(name, surname, employmentDate, position) //call 
    {
        this.numPeople = numPeople;
    }

    public int NumPeople
    {
        get { return numPeople; }
        set { numPeople = value; }
    }

    public override void Print()
    {
        base.Print();  //call 
        Console.WriteLine($"Manages: {NumPeople} people");
    }
}

public class Demo
{
    public void PrintData(Human human)
    {
        human.Print(); 
    }
}

public class Program
{
    public static void Main()
    {
        Human human = new Human("John", "Doe");
        Worker worker = new Worker("Jane", "Smith", new DateTime(2018, 5, 21), "Engineer");
        Manager manager = new Manager("Emily", "Brown", new DateTime(2015, 3, 10), "Team Lead", 10);
        Demo demo = new Demo();

        Console.WriteLine("Human:");
        demo.PrintData(human);

        Console.WriteLine("\nWorker:");
        demo.PrintData(worker);

        Console.WriteLine("\nManager:");
        demo.PrintData(manager);
    }
}

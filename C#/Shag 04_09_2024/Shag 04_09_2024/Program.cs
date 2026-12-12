using System;

public interface IHuman
{
    // Properties
    string HumanName { get; set; }
    string HumanSurname { get; set; }

    int Age();
    void Info(string message);
}

public class Student : IHuman
{
    public int course;
    public string name;
    public string surname;
    public int age;

    public Student(int course, string name, string surname, int age)
    {
        this.course = course;
        this.name = name;
        this.surname = surname;
        this.age = age;
    }

    public string HumanName
    {
        get { return name; }
        set { name = value; }
    }

    public string HumanSurname
    {
        get { return surname; }
        set { surname = value; }
    }

    public int Age() { return age; }

    public void Info(string message)
    {
        Console.WriteLine($"{message}: Student {HumanName} {HumanSurname}, Age: {Age()}, Course: {course}");
    }
}

public class Aspirant : IHuman
{
    public string theme;
    public string name;
    public string surname;
    public int age;

    public Aspirant(string theme, string name, string surname, int age)
    {
        this.theme = theme;
        this.name = name;
        this.surname = surname;
        this.age = age;
    }

    public string HumanName
    {
        get { return name; }
        set { name = value; }
    }

    public string HumanSurname
    {
        get { return surname; }
        set { surname = value; }
    }

    public int Age() { return age; }

    public void Info(string message)
    {
        Console.WriteLine($"{message}: Aspirant {HumanName} {HumanSurname}, Age: {Age()}, Theme: {theme}");
    }
}

public class Program
{
    public static void Main()
    {
        Student student = new Student(3, "John", "Doe", 20);
        student.Info("Student Info");

        Aspirant aspirant = new Aspirant("Artificial Intelligence", "Jane", "Smith", 25);
        aspirant.Info("Aspirant Info");
    }
}

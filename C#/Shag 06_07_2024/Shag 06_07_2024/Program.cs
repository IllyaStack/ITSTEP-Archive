using System;

class Human
{
    protected string surname;
    protected string name;
    protected DateTime birthDate;

    public int Year => birthDate.Year;
    public int Month => birthDate.Month;
    public int Day => birthDate.Day;

    public Human(string surname, string name, DateTime birthDate)
    {
        this.surname = surname;
        this.name = name;
        this.birthDate = birthDate;
    }

    public string Surname
    {
        get { return surname; }
        set { surname = value; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public DateTime BirthDate
    {
        get { return birthDate; }
        set { birthDate = value; }
    }

    public virtual void Info()
    {
        Console.WriteLine($"Name: {name} {surname}, Birth Date: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Year: {Year}, Month: {Month}, Day: {Day}");
    }
}

class Citizen : Human
{
    protected int passportNumber;
    protected string address;

    public Citizen(string surname, string name, DateTime birthDate, int passportNumber, string address)
        : base(surname, name, birthDate) //call
    {
        this.passportNumber = passportNumber;
        this.address = address;
    }

    public int PassportNumber
    {
        get { return passportNumber; }
        set { passportNumber = value; }
    }

    public string Address
    {
        get { return address; }
        set { address = value; }
    }

    public override void Info()
    {
        base.Info();
        Console.WriteLine($"Passport Number: {passportNumber}, Address: {address}");
    }
}

class ForeignCitizen : Citizen
{
    protected string foreignPassportNumber;

    public ForeignCitizen(string surname, string name, DateTime birthDate, int passportNumber, string address, string foreignPassportNumber)
        : base(surname, name, birthDate, passportNumber, address) //call
    {
        this.foreignPassportNumber = foreignPassportNumber;
    }

    public string ForeignPassportNumber
    {
        get { return foreignPassportNumber; }
        set { foreignPassportNumber = value; }
    }

    public override void Info()
    {
        base.Info(); //  Call
        Console.WriteLine($"Foreign Passport Number: {foreignPassportNumber}");
    }
}

class Program
{
    static void Main()
    {
        ForeignCitizen foreignCitizen = new ForeignCitizen("Smith", "John", new DateTime(1985, 5, 20), 123456, "123 Main St, City", "FP987654");
        foreignCitizen.Info();
    }
}

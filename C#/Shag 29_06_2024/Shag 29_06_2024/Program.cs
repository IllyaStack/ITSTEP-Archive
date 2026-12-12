using System;

enum Countries
{
    USA = 1,
    Ukraine = 380,
    Australia = 61,
    Mexico = 52
}

struct Subscriber
{
    private string name;
    private string phoneNumber;
    private string address;
    private Countries code;

    public Subscriber(string name, string phoneNumber, string address, Countries code)
    {
        this.name = name;
        this.phoneNumber = phoneNumber;
        this.address = address;
        this.code = code;
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public string PhoneNumber
    {
        get { return phoneNumber; }
        set { phoneNumber = value; }
    }

    public string Address
    {
        get { return address; }
        set { address = value; }
    }

    public Countries Code
    {
        get { return code; }
        set
        {
            if (Enum.IsDefined(typeof(Countries), value))
            {
                code = value;
            }
            else
            {
                code = Countries.USA; 
            }
        }
    }

    public void Input()
    {
        Console.Write("Enter name: ");
        Name = Console.ReadLine();

        Console.Write("Enter phone number: ");
        PhoneNumber = Console.ReadLine();

        Console.Write("Enter address: ");
        Address = Console.ReadLine();

        Console.Write("Enter country code (1 - USA, 380 - Ukraine, 61 - Australia, 52 - Mexico): ");
        if (int.TryParse(Console.ReadLine(), out int countryCode) && Enum.IsDefined(typeof(Countries), countryCode))
            Code = (Countries)countryCode;
        else
            Code = Countries.USA;
    }
    public void Print()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Phone Number: {PhoneNumber}");
        Console.WriteLine($"Address: {Address}");
        Console.WriteLine($"Country Code: {(int)Code} ({Code})");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Subscriber subscriber;
        subscriber.Input();
        subscriber.Print();
    }
}

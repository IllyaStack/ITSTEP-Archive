using System;

class Shop
{
    private int number;
    private string code;
    private string name;
    private string unit;
    private double priceOld;
    private double priceNew;

    private static int countObjects;

    static Shop()
    {
        countObjects = 0;
    }

    public Shop(int number, string code, string name, string unit, double priceOld, double priceNew)
    {
        this.number = number;
        this.code = code;
        this.name = name;
        this.unit = unit;
        this.priceOld = priceOld;
        this.priceNew = priceNew;
        countObjects++; 
    }

    public Shop() : this(0, "Unknown", "Unknown", "Unknown", 0, 0) { }
    public void GetFields(out int number, out string code, out string name, out string unit, out double priceOld, out double priceNew)
    {
        number = this.number;
        code = this.code;
        name = this.name;
        unit = this.unit;
        priceOld = this.priceOld;
        priceNew = this.priceNew;
    }

    public void SetFields(int number, string code, string name, string unit, double priceOld, double priceNew)
    {
        this.number = number;
        this.code = code;
        this.name = name;
        this.unit = unit;
        this.priceOld = priceOld;
        this.priceNew = priceNew;
    }

    public void ChangePrice(ref double priceNew, ref double priceOld)
    {
        double difference = priceNew - priceOld;
        priceNew -= difference;
    }

    public void Print()
    {
        Console.WriteLine($"Number: {number}");
        Console.WriteLine($"Code: {code}");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Unit: {unit}");
        Console.WriteLine($"Old Price: {priceOld}");
        Console.WriteLine($"New Price: {priceNew}");
    }

    public static void Input(ref Shop shop)
    {
        Console.Write("Enter store number: ");
        int number = int.Parse(Console.ReadLine());
        Console.Write("Enter product code: ");
        string code = Console.ReadLine();
        Console.Write("Enter product name: ");
        string name = Console.ReadLine();
        Console.Write("Enter unit of measurement: ");
        string unit = Console.ReadLine();
        Console.Write("Enter old price: ");
        double priceOld = double.Parse(Console.ReadLine());
        Console.Write("Enter new price: ");
        double priceNew = double.Parse(Console.ReadLine());
        shop = new Shop(number, code, name, unit, priceOld, priceNew);
    }
    public static int GetCountObjects()
    {
        return countObjects;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Shop[] shops = new Shop[3];
        for (int i = 0; i < shops.Length; i++)
            Shop.Input(ref shops[i]);
        foreach (var shop in shops)
        {
            shop.Print();
            Console.WriteLine();
        }
        Console.WriteLine($"Total number of Shop objects created: {Shop.GetCountObjects()}");
    }
}

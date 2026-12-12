using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{

    public Book(string title int year, double price)
    {
        this.title = title;
        this.year = year;
        this.price = price;
    }

    public string Titel
    {
        get => titel;
        set => titel = value;
    }
    public int Year
    {
        get => year;
        set => year = value;
    }
    public double Price
    {
        get => price;
        set => price = value;
    }

    public override string ToString()
    {
        string s = String.Format("Title")
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
    }
}

using static System.Console;

namespace ConsoleApp2
{
    struct BOOK
    {
        private string title;
        private string author;
        int year;
        float price;
        public BOOK(string title, string author, int year, float price)
        {
            this.author = author;
            this.title = title;
            this.year = year;
            this.price = price;
        }

        public string GetTitle() { return title; } 
        public string GetAithor() {  return author; }
            
        public int GetYear() { return year; }

        public float GetPrice() { return price; }   

        public void SetTitle(string title) { this.title = title; }

        public void SetAuthor(string author) { this.author = author; }

        public void SetYear(int year) {  this.year = year; }

        public void SetPrice(float price) {  this.price = price; }

        public void Print(string msg)
        {
            WriteLine(msg);
            WriteLine("Author: " + author);
            WriteLine("Title: " + title);
            WriteLine("Year: " + year);
            WriteLine("Price: " + price);
        }

        public void Input()
        {
            WriteLine("Please, enter data to structure: ");
            Write("Title = ");
            title = ReadLine();
            Write("Author = ");
            author = ReadLine();
            Write("Year = ");
            year = Convert.ToInt32(ReadLine());
            Write("Price = ");
            price = Convert.ToSingle(ReadLine());
            WriteLine("---------------");
        }
    }

    internal class Programm
    {
        static void Main(string[] args)
        {

            BOOK B1 = new BOOK("Programming in C# . Net", "Author-01", 2005, 23.55f);

            B1.Print("B1");

            BOOK B2 = new BOOK();
            B2.Input();
            B2.Print("B2");

        }
    }

}
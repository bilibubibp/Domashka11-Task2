using System;

class Book
{
    private string title;
    private int pages;

    public string Title { get { return title; } set { title = value; } }

    public int Pages
    {
        get { return pages; }
        set
        {
            if (value >= 1 && value <= 1000)
                pages = value;
            else
                Console.WriteLine("Количество страниц должно быть от 1 до 1000!");
        }
    }

    public Book(string title, int pages)
    {
        this.title = title;
        this.Pages = pages;
    }

    public void Read()
    {
        Console.WriteLine($"Читаю книгу {title}, в ней {pages} страниц.");
    }
}

class Program
{
    static void Main()
    {
        Book book = new Book("Война и мир", 500);
        book.Read();
        book.Pages = 0;
        book.Read();

        Console.ReadLine();
    }
}
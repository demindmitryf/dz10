
using System;

public class Book
{
    public string Title;
    public string Author;
    public string Publisher;

    public Book(string title, string author, string publisher)
    {
        Title = title;
        Author = author;
        Publisher = publisher;
    }

    public override string ToString()
    {
        return Title + " | " + Author + " | " + Publisher;
    }
}

public delegate int CompareBooks(Book a, Book b);

public class BookCollection
{
    private Book[] books;

    public BookCollection(Book[] books)
    {
        this.books = books;
    }

    public void Sort(CompareBooks compare)
    {
        for (int i = 0; i < books.Length - 1; i++)
        {
            for (int j = 0; j < books.Length - i - 1; j++)
            {
                if (compare(books[j], books[j + 1]) > 0)
                {
                    Book temp = books[j];
                    books[j] = books[j + 1];
                    books[j + 1] = temp;
                }
            }
        }
    }

    public void Show()
    {
        foreach (Book book in books)
        {
            Console.WriteLine(book);
        }
    }
}

class Program
{
    static int ByTitle(Book a, Book b)
    {
        return string.Compare(a.Title, b.Title);
    }

    static int ByAuthor(Book a, Book b)
    {
        return string.Compare(a.Author, b.Author);
    }

    static int ByPublisher(Book a, Book b)
    {
        return string.Compare(a.Publisher, b.Publisher);
    }

    static void Main()
    {
        Book[] books =
        {
            new Book("Мастер и Маргарита", "Булгаков", "Эксмо"),
            new Book("Преступление и наказание", "Достоевский", "АСТ"),
            new Book("Война и мир", "Толстой", "Азбука")
        };

        BookCollection collection = new BookCollection(books);

        Console.WriteLine("Сортировка по названию:");
        collection.Sort(ByTitle);
        collection.Show();

        Console.WriteLine("Сортировка по автору:");
        collection.Sort(ByAuthor);
        collection.Show();

        Console.WriteLine("Сортировка по издательству:");
        collection.Sort(ByPublisher);
        collection.Show();

        Console.ReadKey();
    }
}


Book[] books = new Book[3];

books[0] = new Book("Suç ve Ceza", "Dostoyevski", 687);
books[1] = new Book("Simyaci", "Paulo Coelho", 184);
books[2] = new Book("1984", "George Orwell", 352);

// foreach ile yazdir
foreach (Book b in books)
{
    Console.WriteLine(b.Info());
}

// en cok sayfali kitabi bul
Book biggest = books[0];

foreach (Book b in books)
{
    if (b.Pages > biggest.Pages)
    {
        biggest = b;
    }
}

Console.WriteLine();
Console.WriteLine("Most pages book: " + biggest.Info());

class Book
{
    private int pages;

    public string Title { get; set; }
    public string Author { get; set; }

    public int Pages
    {
        get { return pages; }
        set
        {
            if (value > 0)
            {
                pages = value;
            }
            else
            {
                Console.WriteLine("Error: Pages must be > 0!");
                pages = 1;
            }
        }
    }

    public Book(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }

    public string Info()
    {
        return Title + " by " + Author + ", " + Pages + " pages";
    }
}
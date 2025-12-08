class Library
{
    private List<Book> freeBooks;
    private List<Book> takenBooks;

    public Library(Book[] books)
    {
        freeBooks = new List<Book>();
        takenBooks = new List<Book>();

        foreach (var book in books)
        {
            if (book.available)
                freeBooks.Add(book);
            else
                takenBooks.Add(book);
        }
    }

    public void takeBook(string name)
    {
        foreach (Book book in freeBooks)
        {
            if (book.name == name)
            {
                freeBooks.Remove(book);
                takenBooks.Add(book);
                book.available = false;
                return;
            }
        }

        Console.WriteLine("Книги то нет -_-");
    }

    public void giveBook(string name)
    {
        foreach (Book book in takenBooks)
        {
            if (book.name == name)
            {
                takenBooks.Remove(book);
                freeBooks.Add(book);
                book.available = true;
                return;
            }
        }

        Console.WriteLine("Такой книги не было!!");
    }

    public void showAllBooks()
    {
        Console.WriteLine(" Свободные книги: ");
        foreach (Book book in freeBooks)
            Console.WriteLine($"{book.name}, {book.year}, доступна : {book.available}");

        Console.WriteLine(" Не свободные книги: ");
        foreach (Book book in takenBooks)
            Console.WriteLine($"{book.name}, {book.year}, доступна : {book.available}");
    }

    public void FilteredBooks(LibraryFilter filter)
    {
        bool found = false;

        List<Book> allBooks = new List<Book>();
        allBooks.AddRange(freeBooks);
        allBooks.AddRange(takenBooks);

        foreach (Book book in allBooks)
        {
            if (filter.State == BookState.Free && !book.available)
                continue;
            if (filter.State == BookState.Taken && book.available)
                continue;

            if (filter.NameContains != null && 
                !book.name.Contains(filter.NameContains, StringComparison.OrdinalIgnoreCase))
                continue;

            if (filter.NameNotContains != null && 
                book.name.Contains(filter.NameNotContains, StringComparison.OrdinalIgnoreCase))
                continue;

            if (filter.Author != null && 
                !book.author.Equals(filter.Author, StringComparison.OrdinalIgnoreCase))
                continue;

            if (filter.NameStartsWith != null && 
                !book.name.StartsWith(filter.NameStartsWith, StringComparison.OrdinalIgnoreCase))
                continue;

            Console.WriteLine($"{book.name}, {book.author}, {book.year}, доступна: {book.available}");
            found = true;
        }

        if (!found)
            Console.WriteLine("Нет книг, подходящих под фильтр.");
    }
}

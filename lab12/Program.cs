class Program
{
    static void Main(string[] args)
    {
        Library library = new Library(
            new Book[]
            {
                new Book() { name = "Анна Каренина", year = 1876, available = true, author = "Лев Толстой" },
                new Book() { name = "Преступление и наказание", year = 1900, available = true, author = "Фёдор Достоевский" },
                new Book() { name = "бла бла бла", year = 1000, available = true, author = "я (в прошлой жизни)" },
                new Book() { name = "The Great Gatsby", year = 1925, available = false, author = "Fitzgerald" }
            }
        );

        library.showAllBooks();
        Console.WriteLine("----------");

        var filter = CreateTestFilter();

        Console.WriteLine("Filter created!");
        Console.WriteLine($"Status = {filter.State}");
        Console.WriteLine($"NameContains = {filter.NameContains}");
        Console.WriteLine($"NameNotContains = {filter.NameNotContains}");
        Console.WriteLine($"Author = {filter.Author}");
        Console.WriteLine($"NameStartsWith = {filter.NameStartsWith}");

        library.FilteredBooks(filter);
    }

    static LibraryFilter CreateTestFilter()
    {
        var filter = new LibraryFilter();
        var input = new InputLibraryFilter(filter);

        input.Status("Taken");
        input.NameContains("The");
        input.NameNotContains("w");
        input.Author("Fitzgerald");
        input.NameStartsWith("The");

        return filter;
    }
}

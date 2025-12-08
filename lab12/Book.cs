class Book
{
    public required string name;
    public required int year;
    public required bool available;
    public required string author;
}

enum BookState
{
    Taken,
    Free,
    Any
}

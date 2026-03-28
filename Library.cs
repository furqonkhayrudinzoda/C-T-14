namespace C_T_14;
public class Library
{
 public string Name { get; set; }
    public List<Book> Books { get; set; }

    public Library(string name)
    {
        Name = name;
        Books = new List<Book>();
    }
    public void AddBook(Book book)
    {
        Books.Add(book);
        Console.WriteLine($"Book '{book.Title}' added.");
    }
    public void RemoveBook(Book book)
    {
        Books.Remove(book);
        Console.WriteLine($"Book '{book.Title}' removed.");
    }
    public Book SearchBook(string title)
    {
        foreach (var book in Books)
        {
            if (book.Title == title)
            {
                return book;
            }
        }
        return null;
    }
}

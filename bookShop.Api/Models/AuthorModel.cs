namespace bookShop.Api.Models;

public class Author
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();

}
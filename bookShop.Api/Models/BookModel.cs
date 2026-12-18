namespace bookShop.Api.Models;

public class Book
{
    public string? Id { get; set; }
    public string? Title { get; set; }
    public string? AuthorId { get; set; }
    public Author? Author { get; set; }
    public string? Description { get; set; }
    public string? Cover { get; set; }
    public string? Genre { get; set; }
    public int PublishedYear { get; set; }
    public DateTime? createdAt { get; set; }
    public DateTime? updatedAt { get; set; } 
}
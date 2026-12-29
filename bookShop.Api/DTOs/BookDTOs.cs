using bookShop.Api.Models;

namespace bookShop.Api.DTOs;

public class BookReadDTO
{
    public string? Id { get; set; }
    public string? Title { get; set; }
    public string? AuthorId { get; set; }
    public string? AuthorName { get; set; }
    public string? Description { get; set; }
    public string? Cover { get; set; }
    public string? Genre { get; set; }
    public int PublishedYear { get; set; }
}

public class BookCreateDTO
{
    public string? Title { get; set; }
    public string? AuthorId { get; set; }
    public string? Description { get; set; }
    public string? Cover { get; set; }
    public string? Genre { get; set; }
    public int PublishedYear { get; set; }
}

public class BookUpdateDTO
{
    public string? Title { get; set; }
    public string? AuthorId { get; set; }
    public string? Description { get; set; }
    public string? Cover { get; set; }
    public string? Genre { get; set; }
    public int? PublishedYear { get; set; }
}

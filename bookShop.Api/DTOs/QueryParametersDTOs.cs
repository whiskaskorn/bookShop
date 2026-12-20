namespace bookShop.Api.DTOs;

public class QueryParametersDTO
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Title { get; set; }
    public string? AuthorId { get; set; }
    public string? AuthorName { get; set; }
    public string? Genre { get; set; }
    public string? SortBy { get; set; }
}
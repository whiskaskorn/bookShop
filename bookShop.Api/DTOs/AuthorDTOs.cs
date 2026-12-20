using bookShop.Api.Models;

namespace bookShop.Api.DTOs;

public class AuthorBookDTO
{
    public string? Id { get; set; }
    public string? Title { get; set; }
}

public class AuthorReadDTO
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public List<AuthorBookDTO> Books { get; set; } = new List<AuthorBookDTO>();
}
public class AuthorCreateDTO
{
    public string? Name { get; set; }
}
public class AuthorUpdateDTO
{
    public string? Name { get; set; }
}
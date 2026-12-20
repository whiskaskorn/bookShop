using bookShop.Api.Models;

namespace bookShop.Api.DTOs;

public class AuthorCreateDTO
{
    public string? Name { get; set; }
}
public class AuthorUpdateDTO
{
    public string? Id { get; set; }
    public string? Name { get; set; }
}
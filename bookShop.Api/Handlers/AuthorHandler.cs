using bookShop.Api.Data;
using bookShop.Api.DTOs;
using bookShop.Api.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace bookShop.Api.Handlers;

public class AuthorHandler
{
    public static async Task<IResult> CreateAsync(IValidator<AuthorCreateDTO> validator,AppDbContext db,AuthorCreateDTO dto)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var isAuthor = await db.Authors.AnyAsync(a => a.Name!.ToLower() == dto.Name!.ToLower());
        if (!isAuthor)
        {
            return Results.BadRequest("Автор вже існує");
        }

        Author author = new Author
        {
            Id = Guid.NewGuid().ToString(),
            Name = dto.Name
        };

        db.Authors.Add(author);
        await db.SaveChangesAsync();

        return Results.Created();
    }
}
using System.ComponentModel.DataAnnotations;
using bookShop.Api.Data;
using bookShop.Api.DTOs;
using bookShop.Api.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace bookShop.Api.Handlers;

public class BookHandler
{
    public static async Task<IResult> CreateAsync(AppDbContext db,IValidator<BookCreateDTO> validator,BookCreateDTO dto)
    {
        var validationResult = validator.Validate(dto);
        if(!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var author = await db.Authors.FindAsync(dto.AuthorId);
        if(author == null)
        {
            return Results.BadRequest("Автора не знайдено");
        }
        var isBook = await db.Books.AnyAsync(b => b.Title!.ToLower() == dto.Title!.ToLower());
        if (!isBook)
        {
            return Results.BadRequest("Книга вже існує");
        }
        
        Book book = new Book
        {
            Id = Guid.NewGuid().ToString(),
            Title = dto.Title,
            Description = dto.Description,
            Author = author,
            AuthorId = author.Id,
            Genre = dto.Genre,
            PublishedYear = dto.PublishedYear,
            createdAt = DateTime.UtcNow
        };

        db.Books.Add(book);
        await db.SaveChangesAsync();

        return Results.Created();
    }
}
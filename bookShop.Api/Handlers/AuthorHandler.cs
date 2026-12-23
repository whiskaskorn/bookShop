using System.Security.Cryptography.X509Certificates;
using bookShop.Api.Data;
using bookShop.Api.DTOs;
using bookShop.Api.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace bookShop.Api.Handlers;

public class AuthorHandler
{
    public static async Task<IResult> GetOneAsync(AppDbContext db, string id)
    {
        var author = await db.Authors.Where(a => a.Id == id).Select(a => new AuthorReadDTO
        {
            Id = a.Id,
            Name = a.Name,
            Books = a.Books.Select(b => new AuthorBookDTO {
                Id = b.Id,
                Title = b.Title
            }).ToList()
        }).FirstOrDefaultAsync();
        if(author == null)
        {
            return Results.NotFound("Автора не знайдено");
        }

        return Results.Ok(author);
    }

    public static async Task<IResult> GetAllAsync(AppDbContext db,string? Name)
    {
        var authorsQuery = db.Authors.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Name))
        {
            authorsQuery = authorsQuery.Where(a => a.Name!.ToLower().Contains(Name.ToLower()));
        }
        var authors = await authorsQuery.Select(a => new AuthorReadDTO
        {
            Id = a.Id,
            Name = a.Name,
            Books = a.Books.Select(b => new AuthorBookDTO
            {
                Id = b.Id,
                Title = b.Title
            }).ToList()
        }).ToListAsync();
        
        return Results.Ok(authors);
    }
    public static async Task<IResult> CreateAsync(IValidator<AuthorCreateDTO> validator,AppDbContext db,AuthorCreateDTO dto)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var isAuthor = await db.Authors.AnyAsync(a => a.Name!.ToLower() == dto.Name!.ToLower());
        if (isAuthor)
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

    public static async Task<IResult> UpdateAsync(string id, AppDbContext db,AuthorUpdateDTO dto,IValidator<AuthorUpdateDTO> validator)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        if (string.IsNullOrWhiteSpace(id))
        {
            return Results.BadRequest("Айді обов'язковий");
        }


        var author = await db.Authors.FindAsync(id);
        if(author == null)
        {
            return Results.NotFound("Автора не знайдено");
        }

        if (!string.IsNullOrWhiteSpace(dto.Name))
        {
            bool isDuplicate = await db.Authors.AnyAsync(a => a.Id != id && a.Name!.ToLower() == dto.Name.ToLower());
            if (isDuplicate)
            {
                return Results.BadRequest("Автор вже існує");
            }

            author.Name = dto.Name;
        }
        
        await db.SaveChangesAsync();
        return Results.Ok("Автора змінено");
    }
    public static async Task<IResult> DeleteAsync(string id,AppDbContext db)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return Results.BadRequest("Айді обов'язковий");
        }

        var author = await db.Authors.FindAsync(id);
        if(author == null)
        {
            return Results.NotFound("Автора не знайдено");
        }
        if(await db.Books.AnyAsync(b => b.AuthorId == id))
        {
            return Results.BadRequest("Спочатку видали або перенеси книги автора");
        }
        db.Authors.Remove(author);
        await db.SaveChangesAsync();

        return Results.NoContent();
    }
}
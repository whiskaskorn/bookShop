using System.ComponentModel.DataAnnotations;
using bookShop.Api.Data;
using bookShop.Api.DTOs;
using bookShop.Api.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace bookShop.Api.Handlers;

public class BookHandler
{
    public static async Task<IResult> GetAllAsync(AppDbContext db,IValidator<QueryParametersDTO> validator,[AsParameters] QueryParametersDTO dto)
    {
        var validationResult = validator.Validate(dto);
        if(!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var bookQuery = db.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(dto.Title))
        {
            bookQuery = bookQuery.Where(b => b.Title!.ToLower().Contains(dto.Title.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(dto.AuthorId))
        {
            bookQuery = bookQuery.Where(b => b.AuthorId == dto.AuthorId);
        }

        if (!string.IsNullOrWhiteSpace(dto.AuthorName))
        {
            bookQuery = bookQuery.Where(b => b.Author!.Name!.ToLower().Contains(dto.AuthorName.ToLower()));
        }
        if (!string.IsNullOrWhiteSpace(dto.Genre))
        {
            bookQuery = bookQuery.Where(b => b.Genre!.ToLower().Contains(dto.Genre.ToLower()));
        }

        var book = await bookQuery
            .OrderBy(b => b.Id)
            .Skip((dto.Page - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .Select(
                b => new BookReadDTO
                {
                    Id = b.Id,
                    Title = b.Title,
                    AuthorId = b.AuthorId,
                    AuthorName = b.Author!.Name,
                    Description = b.Description,
                    Cover = b.Cover,
                    Genre = b.Genre,
                    PublishedYear = b.PublishedYear
                }
            )
            .ToListAsync();
            
        return Results.Ok(book);
    }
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
        var isBook = await db.Books.AnyAsync(b => b.Id == b.AuthorId && b.Title!.ToLower() == dto.Title!.ToLower());
        if (isBook)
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
            Cover = dto.Cover,
            Genre = dto.Genre,
            PublishedYear = dto.PublishedYear,
            createdAt = DateTime.UtcNow
        };

        db.Books.Add(book);
        await db.SaveChangesAsync();

        return Results.Created();
    }

    public static async Task<IResult> UpdateAsync(string id, AppDbContext db,IValidator<BookUpdateDTO> validator, BookUpdateDTO dto)
    {
        var validationResult = validator.Validate(dto);
        if(!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var book = await db.Books.FindAsync(id);
        if(book == null)
        {
            return Results.NotFound("Книгу не знайдено");
        }

        
        if (!string.IsNullOrWhiteSpace(dto.Title))
        {
            book.Title = dto.Title;
        }

        if (!string.IsNullOrWhiteSpace(dto.AuthorId))
        {
            if(!await db.Authors.AnyAsync(a => a.Id == dto.AuthorId))
            {
                return Results.BadRequest("Автора не знайдено");
            }
            book.AuthorId = dto.AuthorId;
        }
        if (!string.IsNullOrWhiteSpace(dto.Description))
        {
            book.Description = dto.Description;
        }
        if (!string.IsNullOrWhiteSpace(dto.Cover))
        {
            book.Cover = dto.Cover;
        }
        if (!string.IsNullOrWhiteSpace(dto.Genre))
        {
            book.Genre = dto.Genre;
        }

        if(dto.PublishedYear != null)
        {
            book.PublishedYear = dto.PublishedYear.Value;
        }

        bool isDuplicate = await db.Books.AnyAsync(b => b.Id != book.Id && b.AuthorId == book.AuthorId && b.Title!.ToLower() == book.Title!.ToLower());
        if (isDuplicate)
        {
            return Results.BadRequest("Книга вже існує");
        }

        book.updatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Results.Ok("Книгу оновлено");
    }

    public static async Task<IResult> DeleteAsync(string id,AppDbContext db)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return Results.BadRequest("Айді обов'язковий");
        }
        
        var book = await db.Books.FindAsync(id);
        if(book == null)
        {
            return Results.NotFound("Книгу не знайдено");
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync();

        return Results.NoContent();
    }
}
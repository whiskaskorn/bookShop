using bookShop.Api.Handlers;

namespace bookShop.Api.Endpoints;

public static class AuthorEndpoints
{
    public static void MapAuthorEndpoints(WebApplication app)
    {
        var author = app.MapGroup("/author").RequireAuthorization();
        author.MapGet("/get/{id}",AuthorHandler.GetOneAsync);
        author.MapGet("/get",AuthorHandler.GetAllAsync);
        author.MapPost("/create",AuthorHandler.CreateAsync);
        author.MapPost("/update/{id}",AuthorHandler.UpdateAsync);
        author.MapPost("/delete/{id}",AuthorHandler.DeleteAsync);
    }
}
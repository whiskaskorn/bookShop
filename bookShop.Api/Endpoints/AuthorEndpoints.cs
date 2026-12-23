using bookShop.Api.Handlers;

namespace bookShop.Api.Endpoints;

public static class AuthorEndpoints
{
    public static void MapAuthorEndpoints(WebApplication app)
    {
        var author = app.MapGroup("/author").RequireAuthorization("AdminOnly");
        author.MapGet("/get/{id}",AuthorHandler.GetOneAsync).AllowAnonymous();
        author.MapGet("/get",AuthorHandler.GetAllAsync).AllowAnonymous();
        author.MapPost("/create",AuthorHandler.CreateAsync);
        author.MapPut("/update/{id}",AuthorHandler.UpdateAsync);
        author.MapDelete("/delete/{id}",AuthorHandler.DeleteAsync);
    }
}
using bookShop.Api.Handlers;

namespace bookShop.Api.Endpoints;

public static class AuthorEndpoints
{
    public static void MapAuthorEndpoints(WebApplication app)
    {
        var author = app.MapGroup("/author").RequireAuthorization();
        author.MapPost("/create",AuthorHandler.CreateAsync);
    }
}
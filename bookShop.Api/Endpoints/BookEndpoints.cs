using bookShop.Api.Handlers;

namespace bookShop.Api.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(WebApplication app)
    {
        var book = app.MapGroup("/book").RequireAuthorization();
        book.MapPost("/create",BookHandler.CreateAsync);
    }
}
using bookShop.Api.Handlers;

namespace bookShop.Api.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(WebApplication app)
    {
        var book = app.MapGroup("/book").RequireAuthorization("AdminOnly");
        book.MapGet("/getAll",BookHandler.GetAllAsync).AllowAnonymous();
        book.MapPost("/create",BookHandler.CreateAsync);
        book.MapPost("/update/{id}",BookHandler.UpdateAsync);
        book.MapPost("/delete/{id}",BookHandler.DeleteAsync);
    }
}
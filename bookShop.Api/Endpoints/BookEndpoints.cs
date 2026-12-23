using bookShop.Api.Handlers;

namespace bookShop.Api.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(WebApplication app)
    {
        var book = app.MapGroup("/book").RequireAuthorization("AdminOnly");
        book.MapGet("/getAll",BookHandler.GetAllAsync).AllowAnonymous();
        book.MapPost("/create",BookHandler.CreateAsync);
        book.MapPut("/update/{id}",BookHandler.UpdateAsync);
        book.MapDelete("/delete/{id}",BookHandler.DeleteAsync);
    }
}
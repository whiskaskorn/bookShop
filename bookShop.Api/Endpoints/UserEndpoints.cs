using bookShop.Api.Handlers;

namespace bookShop.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(WebApplication app)
    {
        var auth = app.MapGroup("/auth");
        auth.MapPost("/registration",UserHandler.Registration);
        auth.MapPost("/login",UserHandler.Login);
        auth.MapPost("/logout",UserHandler.Logout);
        auth.MapGet("/confirm-email",UserHandler.ConfirmEmail);
        auth.MapGet("/me",UserHandler.Me).RequireAuthorization();
        auth.MapPost("/forgot-password",UserHandler.ForgotPassword);
        auth.MapPost("/reset-password",UserHandler.ResetPassword);
        auth.MapPost("/resend-confirmation",UserHandler.ResendConfirmation);
    }
}
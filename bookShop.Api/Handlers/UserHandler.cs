using System.Text;
using bookShop.api.Models;
using bookShop.Api.DTOs;
using bookShop.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
namespace bookShop.Api.Handlers;

public class UserHandler
{
    public static async Task<IResult> Registration(UserRegistrationDTO dto,IValidator<UserRegistrationDTO> validator,UserManager<User> userManager,MailService mailService,HttpContext httpContext)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        User user = new User
        {
            UserName = dto.Username,
            Email = dto.Email
        };
        var result = await userManager.CreateAsync(user,dto.Password!);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        var confirmationEmailLink = $"{baseUrl}/auth/confirm-email?userId={user.Id}&token={encodedToken}";

        await mailService.MessageMail(user,confirmationEmailLink);
        return Results.Created();
    }

    public static async Task<IResult> Login(UserLoginDTO dto,IValidator<UserLoginDTO> validator,SignInManager<User> signInManager,UserManager<User> userManager)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var user = await userManager.FindByEmailAsync(dto.Email!);
        if(user == null)
        {
            return Results.BadRequest("Користувач не знайдений");
        }
        var result = await signInManager.PasswordSignInAsync(user,dto.Password!,isPersistent:dto.RememberMe,lockoutOnFailure:true);
        if (result.IsLockedOut)
        {
            return Results.Problem("Забагато спроб. Спробуйте пізніше.",statusCode: 423);
        }
        if (result.IsNotAllowed)
        {
            return Results.Problem("Підтвердіть пошту", statusCode: 403);
        }
        if (!result.Succeeded)
        {
            return Results.Unauthorized();
        }

        return Results.Ok();
    }

    public static async Task<IResult> Logout(SignInManager<User> signInManager)
    {
        await signInManager.SignOutAsync();
        return Results.Ok();
    }

    public static async Task<IResult> ConfirmEmail(string userId,string token,UserManager<User> userManager)
    {
        if(string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
        {
            return Results.BadRequest("Некоректне посилання підтвердження");
        }
        var user = await userManager.FindByIdAsync(userId);
        if(user == null)
        {
            return Results.BadRequest("Користувача не знайдено");
        }
        if (user.EmailConfirmed)
        {
            return Results.Ok("Пошта вже підтверджена");
        }

        var decodedBytes = WebEncoders.Base64UrlDecode(token);
        string decodedToken = Encoding.UTF8.GetString(decodedBytes);

        var result = await userManager.ConfirmEmailAsync(user,decodedToken);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }
        return Results.Ok("Пошту підтвердженно");
    }
}
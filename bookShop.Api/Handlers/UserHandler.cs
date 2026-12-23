using System.Security.Claims;
using System.Text;
using bookShop.Api.Models;
using bookShop.Api.DTOs;
using bookShop.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using bookShop.Api.Data;

namespace bookShop.Api.Handlers;
public class UserHandler
{
    public static async Task<IResult> Registration(AppDbContext db,UserRegistrationDTO dto,IValidator<UserRegistrationDTO> validator,UserManager<User> userManager,MailService mailService,HttpContext httpContext)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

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
        var resultUser = await userManager.CreateAsync(user,dto.Password!);
        if (!resultUser.Succeeded)
        {
            return Results.BadRequest(resultUser.Errors);
        }

        var resultRole = await userManager.AddToRoleAsync(user,"User");
        if (!resultRole.Succeeded)
        {
            return Results.BadRequest(resultRole.Errors);
        }

        await transaction.CommitAsync();

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        var confirmationEmailLink = $"{baseUrl}/auth/confirm-email?userId={user.Id}&token={encodedToken}";

        try
        {
            await mailService.MessageMail(user,confirmationEmailLink);
        }
        catch (Exception exception) 
        {
            Console.WriteLine(exception.Message);
            return Results.BadRequest("Акаунт створено, але лист не надіслано");
        }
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
        string decodedToken;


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

        try
        {
            var decodedBytes = WebEncoders.Base64UrlDecode(token);
            decodedToken = Encoding.UTF8.GetString(decodedBytes);
        }
        catch (Exception exception)
        {
            
            Console.WriteLine(exception.Message);
            return Results.BadRequest("Зіпсований токен");
        }
        

        var result = await userManager.ConfirmEmailAsync(user,decodedToken);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }
        return Results.Ok("Пошту підтвердженно");
    }

    public static async Task<IResult> ResendConfirmation(IValidator<UserForgotPasswordDTO> validator,UserForgotPasswordDTO dto,UserManager<User> userManager,MailService mailService,HttpContext httpContext)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var user = await userManager.FindByEmailAsync(dto.Email!);
        if(user == null)
        {
            return Results.BadRequest("Користувача не знайдено");
        }

        if (user.EmailConfirmed)
        {
            return Results.Ok();
        }

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        var confirmationEmailLink = $"{baseUrl}/auth/confirm-email?userId={user.Id}&token={encodedToken}";

        try
        {
            await mailService.MessageMail(user,confirmationEmailLink);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
        }
        return Results.Ok("Лист надіслано");
    }

    public static IResult Me(ClaimsPrincipal claimsPrincipal)
    {
        var user = new
        {
            UserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier),
            UserName = claimsPrincipal.Identity?.Name,
            Email = claimsPrincipal.FindFirstValue(ClaimTypes.Email),
        };
        return Results.Ok(user);
    }
    public static async Task<IResult> ForgotPassword(HttpContext httpContext,MailService mailService,UserManager<User> userManager,UserForgotPasswordDTO dto,IValidator<UserForgotPasswordDTO> validator)
    {
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }
        var user = await userManager.FindByEmailAsync(dto.Email!);
        if(user == null)
        {
            return Results.BadRequest("Не знайдено користувача");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        string encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        // string baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        // string ResetPasswordLink = $"{baseUrl}/auth/reset-password?userId={user.Id}&token={encodedToken}";
        try
        {
            await mailService.MessageMail2(user,encodedToken);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
            return Results.BadRequest("Лист не відправився");
        }
        return Results.Ok();
    }

    public static async Task<IResult> ResetPassword(IValidator<UserResetPasswordDTO> validator,UserResetPasswordDTO dto,UserManager<User> userManager)
    {
        string decodedToken;

        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var user = await userManager.FindByEmailAsync(dto.Email!);
        if(user == null)
        {
            return Results.BadRequest("Користувач не знайдений");
        }

        try
        {
            decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token!));
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
            return Results.BadRequest("Зіпсований токен");
        }
        
        var result = await userManager.ResetPasswordAsync(user,decodedToken,dto.NewPassword!);
        if (!result.Succeeded)
        {
            return Results.BadRequest("Не вдалося скинути пароль");
        }
        
        return Results.Ok("Пароль змінений");
    }
}
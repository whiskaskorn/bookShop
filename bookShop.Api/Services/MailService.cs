using bookShop.Api.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace bookShop.Api.Services;

public class MailService
{
    string? appPassword {get; set; }
    public MailService(IConfiguration configuration)
    {
       appPassword = configuration.GetValue<string>("MyPrivateData:AppPassword")!;
    }
    private async Task SendMail(MimeMessage message)
    {
        using (var client = new SmtpClient())
        {
            await client.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync("whiskaskorn@gmail.com",appPassword!);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
    public async Task MessageMail(User user,string confirmationEmailLink)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Whiskas","whiskaskorn@gmail.com"));
        message.To.Add(new MailboxAddress($"{user.UserName}",$"{user.Email}"));
        message.Subject = "Confirm your Email";

        message.Body = new TextPart("html")
        {
            Text = $"Натисніть <a href='{confirmationEmailLink}'>тут</a>, щоб підтвердити акаунт."
        };
        await SendMail(message);
    }

    public async Task MessageMail2(User user,string confirmationResetPasswordLink,string encodedToken)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Whiskas","whiskaskorn@gmail.com"));
        message.To.Add(new MailboxAddress($"{user.UserName}",$"{user.Email}"));
        message.Subject = "Reset your Password";

        message.Body = new TextPart("html")
        {
            Text = $"Натисніть <a href='{confirmationResetPasswordLink}'>тут</a>, щоб скинути пароль. Введіть токен: {encodedToken}"
        };
        await SendMail(message);
    }
}
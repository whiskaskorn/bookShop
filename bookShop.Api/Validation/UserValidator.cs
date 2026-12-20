using bookShop.Api.DTOs;
using FluentValidation;
namespace bookShop.Api.Validation;

public class UserRegistrationValidator : AbstractValidator<UserRegistrationDTO>
{
    public UserRegistrationValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Поле не може бути пустим!").Length(3,30).WithMessage("Ім'я має бути від 3 до 30 символів");
        RuleFor(x =>x.Email).NotEmpty().WithMessage("Поле не може бути пустим!").EmailAddress().WithMessage("Некоретний формат пошти!");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Поле не може бути пустим!");
    }
}

public class UserLoginValidator : AbstractValidator<UserLoginDTO>
{
    public UserLoginValidator()
    {
        RuleFor(x =>x.Email).NotEmpty().WithMessage("Поле не може бути пустим!").EmailAddress().WithMessage("Некоретний формат пошти!");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Поле не може бути пустим!");
    }
}

public class UserForgotPasswordValidator : AbstractValidator<UserForgotPasswordDTO>
{
    public UserForgotPasswordValidator()
    {
        RuleFor(x =>x.Email).NotEmpty().WithMessage("Поле не може бути пустим!").EmailAddress().WithMessage("Некоретний формат пошти!");
    }
}

public class UserResetPasswordValidator : AbstractValidator<UserResetPasswordDTO>
{
    public UserResetPasswordValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Поле не може бути пустим!").EmailAddress().WithMessage("Некоретний формат пошти!");
        RuleFor(x => x.Token).NotEmpty().WithMessage("Поле не може бути пустим!");
        RuleFor(x => x.NewPassword).NotEmpty().WithMessage("Поле не може бути пустим!");
    }
}
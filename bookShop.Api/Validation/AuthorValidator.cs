using bookShop.Api.DTOs;
using FluentValidation;

namespace bookShop.Api.Validation;

public class AuthorCreateValidator : AbstractValidator<AuthorCreateDTO>
{
    public AuthorCreateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Поле не може бути пустим").Length(1,50).WithMessage("Поле повинно містити від 1 до 50 символів");
    }
}

public class AuthorUpdateValidator : AbstractValidator<AuthorUpdateDTO>
{
    public AuthorUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Поле не може бути пустим").Length(1,50).WithMessage("Поле повинно містити від 1 до 50 символів");
    }
}
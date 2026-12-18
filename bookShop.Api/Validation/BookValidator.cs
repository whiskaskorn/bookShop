using bookShop.Api.DTOs;
using FluentValidation;

namespace bookShop.Api.Validation;

public class BookCreateValidator : AbstractValidator<BookCreateDTO>
{
    public BookCreateValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Поле не може бути пустим!").Length(1,250).WithMessage("Поле має бути від 1 до 250 символів");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Поле не може бути пустим!").Length(10,2500).WithMessage("Поле має бути від 10 до 2500 символів");
        RuleFor(x => x.Cover);
        RuleFor(x => x.Genre).NotEmpty().WithMessage("Поле не може бути пустим!").Length(1,250).WithMessage("Поле має бути від 2 до 50 символів");
        RuleFor(x => x.PublishedYear).InclusiveBetween(DateTime.Now.Year - 1000,DateTime.Now.Year).WithMessage("Некоректний рік видання");
    }
}
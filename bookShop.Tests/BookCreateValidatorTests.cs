using bookShop.Api.DTOs;
using bookShop.Api.Validation;
using FluentValidation.TestHelper;
using Xunit;

namespace bookShop.Tests;

public class BookCreateValidatorTests
{
    private BookCreateDTO CreateValidDto()
    {
        BookCreateDTO dto = new BookCreateDTO();
        dto.Title = "Dune";
        dto.AuthorId = "author-1";
        dto.Description = "A story about a desert planet";
        dto.Genre = "Fantasy";
        dto.PublishedYear = 1965;
        return dto;
    }
    [Fact]
    public void Validate_AllFieldsCorrect_HasNoErrors()
    {
        var validator = new BookCreateValidator();
        var dto = CreateValidDto();

        TestValidationResult<BookCreateDTO> result = validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_DescriptionTooShort_HasError()
    {
        var validator = new BookCreateValidator();
        var dto = CreateValidDto();
        dto.Description = "a";
        TestValidationResult<BookCreateDTO> result = validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Validate_YearInFuture_HasError()
    {
        var validator = new BookCreateValidator();
        var dto = CreateValidDto();
        dto.PublishedYear = DateTime.Now.Year + 1;

        TestValidationResult<BookCreateDTO> result = validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.PublishedYear);
    }
}
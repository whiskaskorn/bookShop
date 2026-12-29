using bookShop.Api.DTOs;
using bookShop.Api.Validation;
using FluentValidation.Results;
using Xunit;

namespace bookShop.Tests;

public class AuthorCreateValidatorTests
{
    [Fact]
    public void Validate_NameIsCorrect_ReturnsValid()
    {
        // Arange
        AuthorCreateValidator validator = new AuthorCreateValidator();
        AuthorCreateDTO dto = new AuthorCreateDTO();
        dto.Name = "George Orwell";

        //Act
        var validationResult = validator.Validate(dto);

        //Asert
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void Validate_NameIsEmpty_ReturnsError()
    {
        //Arange
        AuthorCreateValidator validator = new AuthorCreateValidator();
        AuthorCreateDTO dto = new AuthorCreateDTO();
        dto.Name = "";

        //Act
        var validationResult = validator.Validate(dto);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Equal("Name",validationResult.Errors[0].PropertyName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Validate_NameIsBlank_ReturnsError(string? name)
    {
        //Arange
        AuthorCreateValidator validator = new AuthorCreateValidator();
        AuthorCreateDTO dto = new AuthorCreateDTO();
        dto.Name = name;

        //Act
        var validationResult = validator.Validate(dto);

        //Assert
        Assert.False(validationResult.IsValid);
    }

    [Theory]
    [InlineData(1,true)]
    [InlineData(50,true)]
    [InlineData(51,false)]
    public void Validate_NameLength_ReturnExpectedResults(int length,bool expected)
    {
        var validator = new AuthorCreateValidator();
        var dto = new AuthorCreateDTO();
        dto.Name = new string('a',length);

        var validationResult = validator.Validate(dto);

        Assert.Equal(expected,validationResult.IsValid);
    }
}
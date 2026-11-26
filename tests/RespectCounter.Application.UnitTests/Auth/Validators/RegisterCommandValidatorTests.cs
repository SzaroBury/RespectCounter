using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Auth.Commands;
using RespectCounter.Application.Auth.Validators;
using RespectCounter.Application.Shared.Contracts;

namespace RespectCounter.Application.UnitTests.Auth.Validators;

public class RegisterCommandValidatorTests
{
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly RegisterCommandValidator _validator;

    public RegisterCommandValidatorTests()
    {
        _identityService
            .Setup(x => x.IsUniqueEmailAdressAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.IsUniqueUsernameAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new RegisterCommandValidator(_identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenRegistrationDataIsValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new RegisterCommand(
                "test@example.com",
                "test-user",
                "password123",
                "password123"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
        _identityService.Verify(
            x => x.IsUniqueEmailAdressAsync("test@example.com", It.IsAny<CancellationToken>()),
            Times.Once);
        _identityService.Verify(
            x => x.IsUniqueUsernameAsync("test-user", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Validate_WhenEmailIsInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new RegisterCommand(
                "not-an-email",
                "test-user",
                "password123",
                "password123"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public async Task Validate_WhenUsernameOrPasswordIsEmpty_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new RegisterCommand("test@example.com", "", "", ""),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Username);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public async Task Validate_WhenPasswordConfirmationDoesNotMatch_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new RegisterCommand(
                "test@example.com",
                "test-user",
                "password123",
                "different-password"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ConfirmPassword);
    }

    [Fact]
    public async Task Validate_WhenEmailIsAlreadyUsed_ShouldFail()
    {
        _identityService
            .Setup(x => x.IsUniqueEmailAdressAsync(
                "used@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new RegisterCommand(
                "used@example.com",
                "test-user",
                "password123",
                "password123"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public async Task Validate_WhenUsernameIsAlreadyUsed_ShouldFail()
    {
        _identityService
            .Setup(x => x.IsUniqueUsernameAsync(
                "used-user",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new RegisterCommand(
                "test@example.com",
                "used-user",
                "password123",
                "password123"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Username);
    }
}

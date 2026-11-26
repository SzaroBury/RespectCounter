using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Auth.Commands;
using RespectCounter.Application.Auth.Validators;
using RespectCounter.Application.Shared.Contracts;

namespace RespectCounter.Application.UnitTests.Auth.Validators;

public class LoginCommandValidatorTests
{
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly LoginCommandValidator _validator;

    public LoginCommandValidatorTests()
    {
        _identityService
            .Setup(x => x.ExistsByUsernameOrEmailAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new LoginCommandValidator(_identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenUsernameAndPasswordAreProvided_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new LoginCommand("test-user", "password123"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
        _identityService.Verify(
            x => x.ExistsByUsernameOrEmailAsync("test-user", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Validate_WhenUsernameIsEmpty_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new LoginCommand("", "password123"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Username);
    }

    [Fact]
    public async Task Validate_WhenPasswordIsEmpty_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new LoginCommand("test-user", ""),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public async Task Validate_WhenUsernameDoesNotExist_ShouldFail()
    {
        _identityService
            .Setup(x => x.ExistsByUsernameOrEmailAsync(
                "missing-user",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new LoginCommand("missing-user", "password123"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Username);
    }
}

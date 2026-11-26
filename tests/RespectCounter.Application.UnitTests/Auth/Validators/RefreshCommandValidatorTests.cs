using FluentValidation.TestHelper;
using RespectCounter.Application.Auth.Commands;
using RespectCounter.Application.Auth.Validators;

namespace RespectCounter.Application.UnitTests.Auth.Validators;

public class RefreshCommandValidatorTests
{
    private readonly RefreshCommandValidator _validator = new();

    [Fact]
    public async Task Validate_WhenRefreshTokenIsProvided_ShouldPass()
    {
        var token = $"{Convert.ToBase64String(new byte[32])}.{Guid.NewGuid():N}";

        var result = await _validator.TestValidateAsync(
            new RefreshCommand(token),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenRefreshTokenIsEmpty_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new RefreshCommand(""),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.RefreshToken);
    }

    [Fact]
    public async Task Validate_WhenRefreshTokenHasInvalidFormat_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new RefreshCommand("not-a-valid-refresh-token"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.RefreshToken);
    }
}

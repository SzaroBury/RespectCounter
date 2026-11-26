using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Auth.Commands;
using RespectCounter.Application.Auth.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Auth.Validators;

public class LogoutCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly LogoutCommandValidator _validator;

    public LogoutCommandValidatorTests()
    {
        _repository
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new LogoutCommandValidator(_repository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenUserExists_ShouldPass()
    {
        var userId = Guid.NewGuid();

        var result = await _validator.TestValidateAsync(
            new LogoutCommand(userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
        _repository.Verify(
            x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()),
            Times.Once);
        _identityService.Verify(
            x => x.ExistsAsync(userId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public async Task Validate_WhenUserIdIsEmptyOrInvalid_ShouldFail(string userId)
    {
        var result = await _validator.TestValidateAsync(
            new LogoutCommand(userId),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
        _repository.Verify(
            x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _identityService.Verify(
            x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenUserProfileDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new LogoutCommand(userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }

    [Fact]
    public async Task Validate_WhenUserIdentityDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _identityService
            .Setup(x => x.ExistsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new LogoutCommand(userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

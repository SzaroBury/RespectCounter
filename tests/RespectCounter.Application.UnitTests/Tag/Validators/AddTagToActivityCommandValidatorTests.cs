using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Tag.Commands;
using RespectCounter.Application.Tag.Validators;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Tag.Validators;

public class AddTagToActivityCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddTagToActivityCommandValidator _validator;

    public AddTagToActivityCommandValidatorTests()
    {
        _repository
            .Setup(x => x.ExistsAsync<Domain.Model.Activity>(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _repository
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new AddTagToActivityCommandValidator(_repository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenActivityTagNameAndUserAreValid_ShouldPass()
    {
        var command = new AddTagToActivityCommand(
            Guid.NewGuid().ToString(),
            "Sports",
            Guid.NewGuid().ToString());

        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public async Task Validate_WhenActivityIdIsInvalidOrMissing_ShouldFail(string activityId)
    {
        var result = await _validator.TestValidateAsync(
            new AddTagToActivityCommand(activityId, "Sports", Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId);
        _repository.Verify(
            x => x.ExistsAsync<Domain.Model.Activity>(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenActivityDoesNotExist_ShouldFail()
    {
        var activityId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<Domain.Model.Activity>(
                activityId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new AddTagToActivityCommand(
                activityId.ToString(),
                "Sports",
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId);
    }

    [Fact]
    public async Task Validate_WhenTagNameIsEmpty_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new AddTagToActivityCommand(
                Guid.NewGuid().ToString(),
                "",
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.TagName);
    }

    [Fact]
    public async Task Validate_WhenUserDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new AddTagToActivityCommand(
                Guid.NewGuid().ToString(),
                "Sports",
                userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

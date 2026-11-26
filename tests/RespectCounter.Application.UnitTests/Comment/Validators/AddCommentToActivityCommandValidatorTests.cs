using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Comment.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Comment.Validators;

public class AddCommentToActivityCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddCommentToActivityCommentCommandValidator _validator;

    public AddCommentToActivityCommandValidatorTests()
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

        _validator = new AddCommentToActivityCommentCommandValidator(
            _repository.Object,
            _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenActivityUserAndContentAreValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new AddCommentToActivityCommand(
                Guid.NewGuid().ToString(),
                "A comment",
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public async Task Validate_WhenActivityIdIsInvalidOrMissing_ShouldFail(string activityId)
    {
        var result = await _validator.TestValidateAsync(
            new AddCommentToActivityCommand(activityId, "A comment", Guid.NewGuid().ToString()),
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
            new AddCommentToActivityCommand(activityId.ToString(), "A comment", Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId);
    }

    [Fact]
    public async Task Validate_WhenContentIsEmpty_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new AddCommentToActivityCommand(
                Guid.NewGuid().ToString(),
                "",
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Content);
    }

    [Fact]
    public async Task Validate_WhenUserDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new AddCommentToActivityCommand(
                Guid.NewGuid().ToString(),
                "A comment",
                userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

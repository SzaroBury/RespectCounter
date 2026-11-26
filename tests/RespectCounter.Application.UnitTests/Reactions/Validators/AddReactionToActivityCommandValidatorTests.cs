using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Reactions.Commands;
using RespectCounter.Application.Reactions.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Reactions.Validators;

public class AddReactionToActivityCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddReactionToActivityCommandValidator _validator;

    public AddReactionToActivityCommandValidatorTests()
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

        _validator = new AddReactionToActivityCommandValidator(_repository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenActivityReactionAndUserAreValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new AddReactionToActivityCommand(
                Guid.NewGuid().ToString(),
                (int)ReactionType.Like,
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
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
            new AddReactionToActivityCommand(
                activityId.ToString(),
                (int)ReactionType.Like,
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId);
    }

    [Fact]
    public async Task Validate_WhenReactionTypeIsInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new AddReactionToActivityCommand(
                Guid.NewGuid().ToString(),
                999,
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ReactionType);
    }

    [Fact]
    public async Task Validate_WhenUserDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new AddReactionToActivityCommand(
                Guid.NewGuid().ToString(),
                (int)ReactionType.Like,
                userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

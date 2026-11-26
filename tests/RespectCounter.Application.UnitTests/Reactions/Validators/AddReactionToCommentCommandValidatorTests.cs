using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Reactions.Commands;
using RespectCounter.Application.Reactions.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using DomainComment = RespectCounter.Domain.Model.Comment;

namespace RespectCounter.Application.UnitTests.Reactions.Validators;

public class AddReactionToCommentCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddReactionToCommentCommandValidator _validator;

    public AddReactionToCommentCommandValidatorTests()
    {
        _repository
            .Setup(x => x.ExistsAsync<DomainComment>(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _repository
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new AddReactionToCommentCommandValidator(_repository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenCommentReactionAndUserAreValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new AddReactionToCommentCommand(
                Guid.NewGuid().ToString(),
                (int)ReactionType.Like,
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenCommentDoesNotExist_ShouldFail()
    {
        var commentId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<DomainComment>(commentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new AddReactionToCommentCommand(
                commentId.ToString(),
                (int)ReactionType.Like,
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.CommentId);
    }

    [Fact]
    public async Task Validate_WhenReactionTypeIsInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new AddReactionToCommentCommand(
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
            new AddReactionToCommentCommand(
                Guid.NewGuid().ToString(),
                (int)ReactionType.Like,
                userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

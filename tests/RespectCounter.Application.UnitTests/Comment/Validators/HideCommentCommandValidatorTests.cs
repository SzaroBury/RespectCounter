using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Comment.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainComment = RespectCounter.Domain.Model.Comment;

namespace RespectCounter.Application.UnitTests.Comment.Validators;

public class HideCommentCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly HideCommentCommandValidator _validator;

    public HideCommentCommandValidatorTests()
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

        _validator = new HideCommentCommandValidator(_repository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenCommentAndUserExist_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new HideCommentCommand(Guid.NewGuid().ToString(), Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public async Task Validate_WhenCommentIdIsInvalidOrMissing_ShouldFail(string commentId)
    {
        var result = await _validator.TestValidateAsync(
            new HideCommentCommand(commentId, Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.CommentId);
        _repository.Verify(
            x => x.ExistsAsync<DomainComment>(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenCommentDoesNotExist_ShouldFail()
    {
        var commentId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<DomainComment>(
                commentId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new HideCommentCommand(commentId.ToString(), Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.CommentId);
    }

    [Fact]
    public async Task Validate_WhenUserDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new HideCommentCommand(Guid.NewGuid().ToString(), userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

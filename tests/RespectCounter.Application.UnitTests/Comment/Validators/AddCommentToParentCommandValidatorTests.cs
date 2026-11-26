using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Comment.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainComment = RespectCounter.Domain.Model.Comment;

namespace RespectCounter.Application.UnitTests.Comment.Validators;

public class AddCommentToParentCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddCommentToParentCommentCommandValidator _validator;

    public AddCommentToParentCommandValidatorTests()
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

        _validator = new AddCommentToParentCommentCommandValidator(
            _repository.Object,
            _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenParentUserAndContentAreValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new AddCommentToParentCommentCommand(
                Guid.NewGuid().ToString(),
                "A reply",
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenParentCommentDoesNotExist_ShouldFail()
    {
        var parentCommentId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<DomainComment>(
                parentCommentId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new AddCommentToParentCommentCommand(
                parentCommentId.ToString(),
                "A reply",
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ParentCommentId);
    }

    [Fact]
    public async Task Validate_WhenContentIsEmpty_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new AddCommentToParentCommentCommand(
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
            new AddCommentToParentCommentCommand(
                Guid.NewGuid().ToString(),
                "A reply",
                userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

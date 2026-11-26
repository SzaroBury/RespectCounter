using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Comment.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Comment.Validators;

public class AddCommentToPersonCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddCommentToPersonCommentCommandValidator _validator;

    public AddCommentToPersonCommandValidatorTests()
    {
        _repository
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _repository
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new AddCommentToPersonCommentCommandValidator(
            _repository.Object,
            _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenPersonUserAndContentAreValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new AddCommentToPersonCommand(
                Guid.NewGuid().ToString(),
                "A comment",
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenPersonDoesNotExist_ShouldFail()
    {
        var personId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(
                personId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new AddCommentToPersonCommand(
                personId.ToString(),
                "A comment",
                Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId);
    }

    [Fact]
    public async Task Validate_WhenContentIsEmpty_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new AddCommentToPersonCommand(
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
            new AddCommentToPersonCommand(
                Guid.NewGuid().ToString(),
                "A comment",
                userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

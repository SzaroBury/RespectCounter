using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Comment.Queries;
using RespectCounter.Application.Comment.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Comment.Validators;

public class GetCommentsForPersonQueryValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly GetCommentsForPersonQueryValidator _validator;

    public GetCommentsForPersonQueryValidatorTests()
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

        _validator = new GetCommentsForPersonQueryValidator(
            _repository.Object,
            _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenQueryIsValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new GetCommentsForPersonQuery(Guid.NewGuid().ToString(), 0, 1, 20),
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
            new GetCommentsForPersonQuery(personId.ToString(), 0, 1, 20),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId);
    }

    [Fact]
    public async Task Validate_WhenPagingOrLevelsAreInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new GetCommentsForPersonQuery(Guid.NewGuid().ToString(), 6, 0, 101),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Page);
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
        result.ShouldHaveValidationErrorFor(x => x.Levels);
    }

    [Fact]
    public async Task Validate_WhenSortOrderIsInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new GetCommentsForPersonQuery(
                Guid.NewGuid().ToString(),
                0,
                1,
                20,
                "Unknown"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Order);
    }

    [Fact]
    public async Task Validate_WhenUserDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new GetCommentsForPersonQuery(
                Guid.NewGuid().ToString(),
                0,
                1,
                20,
                UserId: userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

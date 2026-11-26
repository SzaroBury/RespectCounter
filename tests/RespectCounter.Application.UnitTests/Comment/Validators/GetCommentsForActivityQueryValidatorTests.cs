using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Comment.Queries;
using RespectCounter.Application.Comment.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Comment.Validators;

public class GetCommentsForActivityQueryValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly GetCommentsForActivityQueryValidator _validator;

    public GetCommentsForActivityQueryValidatorTests()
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

        _validator = new GetCommentsForActivityQueryValidator(
            _repository.Object,
            _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenQueryIsValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new GetCommentsForActivityQuery(Guid.NewGuid().ToString(), 0, 1, 20),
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
            new GetCommentsForActivityQuery(activityId.ToString(), 0, 1, 20),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId);
    }

    [Fact]
    public async Task Validate_WhenPagingOrLevelsAreInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new GetCommentsForActivityQuery(Guid.NewGuid().ToString(), 6, 0, 101),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Page);
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
        result.ShouldHaveValidationErrorFor(x => x.Levels);
    }

    [Fact]
    public async Task Validate_WhenSortOrderIsInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new GetCommentsForActivityQuery(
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
            new GetCommentsForActivityQuery(
                Guid.NewGuid().ToString(),
                0,
                1,
                20,
                UserId: userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Person.Queries;
using RespectCounter.Application.Person.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Person.Validators;

public class GetPersonsQueryValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly GetPersonsQueryValidator _validator;

    public GetPersonsQueryValidatorTests()
    {
        _repository
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new GetPersonsQueryValidator(_repository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenQueryIsValid_ShouldNotHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            new GetPersonsQuery(null, null, null, null, 1, 10, null),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenSortOrderIsInvalid_ShouldHaveValidationError()
    {
        var result = await _validator.TestValidateAsync(
            new GetPersonsQuery(null, null, null, "Unknown", 1, 10, null),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Order);
    }

    [Fact]
    public async Task Validate_WhenPagingValuesAreInvalid_ShouldHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            new GetPersonsQuery(null, null, null, null, 0, 0, null),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Page);
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public async Task Validate_WhenUserDoesNotExist_ShouldHaveValidationError()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new GetPersonsQuery(null, null, null, null, 1, 10, userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

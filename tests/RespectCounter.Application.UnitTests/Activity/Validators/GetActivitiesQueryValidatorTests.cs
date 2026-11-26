using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Activity.Queries;
using RespectCounter.Application.Activity.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Activity.Validators;

public class GetActivitiesQueryValidatorTests
{
    private readonly GetActivitiesQueryValidator _validator;
    private readonly Mock<IReadOnlyRepository> _mockRORepository = new();
    private readonly Mock<IIdentityService> _mockIdentityService = new();
    private readonly Guid _validPersonId = Guid.NewGuid();
    private readonly Guid _validUserId = Guid.NewGuid();

    public GetActivitiesQueryValidatorTests()
    {
        _mockRORepository
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockRORepository
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockIdentityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new GetActivitiesQueryValidator(_mockRORepository.Object, _mockIdentityService.Object);
    }

    private GetActivitiesQuery CreateQuery(
        string? personId = null,
        string? order = null,
        string? userId = null) =>
        new(
            Search: "",
            PersonId: personId ?? _validPersonId.ToString(),
            Type: null,
            Tags: null,
            Status: null,
            Order: order ?? "LatestAdded",
            Page: 1,
            PageSize: 10,
            UserId: userId ?? _validUserId.ToString(),
            CurrentUserId: null);

    [Fact]
    public async Task Validate_WhenAllDataIsValid_ShouldNotHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenAllOptionalFieldsAreEmpty_ShouldNotHaveValidationErrors()
    {
        var query = new GetActivitiesQuery(
            Search: null,
            PersonId: null,
            Type: null,
            Tags: null,
            Status: null,
            Order: null,
            Page: 1,
            PageSize: 10,
            UserId: null,
            CurrentUserId: null);

        var result = await _validator.TestValidateAsync(
            query,
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenPersonIdIsWhitespace_ShouldNotValidate()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(personId: "  "),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveValidationErrorFor(x => x.PersonId);
        _mockRORepository.Verify(
            x => x.ExistsAsync<Domain.Model.Person>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenOrderIsWhitespace_ShouldNotValidate()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(order: "  "),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveValidationErrorFor(x => x.Order);
    }

    [Fact]
    public async Task Validate_WhenUserIdIsWhitespace_ShouldNotValidate()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(userId: "  "),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveValidationErrorFor(x => x.UserId);
        _mockRORepository.Verify(
            x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _mockIdentityService.Verify(
            x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenPersonIdIsNotAGuid_ShouldHaveErrorAndStopChain()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(personId: "not-a-guid"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId);
        _mockRORepository.Verify(
            x => x.ExistsAsync<Domain.Model.Person>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenOrderIsOutsideEnumRange_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(order: "not-an-order"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Order);
    }

    [Fact]
    public async Task Validate_WhenUserIdIsNotAGuid_ShouldHaveErrorAndStopChain()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(userId: "not-a-guid"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
        _mockRORepository.Verify(
            x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _mockIdentityService.Verify(
            x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenPersonDoesNotExist_ShouldHaveError()
    {
        _mockRORepository
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(_validPersonId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            CreateQuery(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId)
            .WithErrorMessage($"Person with the ID '{_validPersonId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenUserProfileCheckFails_ShouldHaveError()
    {
        _mockRORepository
            .Setup(x => x.ExistsAsync<User>(_validUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            CreateQuery(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage($"User profile with the ID '{_validUserId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenUserIdentityCheckFails_ShouldHaveError()
    {
        _mockIdentityService
            .Setup(x => x.ExistsAsync(_validUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            CreateQuery(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage($"User identity with the ID '{_validUserId}' not found.");
    }
}

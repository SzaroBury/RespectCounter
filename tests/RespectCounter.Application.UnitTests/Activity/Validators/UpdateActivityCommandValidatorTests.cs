using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Activity.Commands;
using RespectCounter.Application.Activity.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Activity.Validators;

public class UpdateActivityCommandValidatorTests
{
    private readonly UpdateActivityCommandValidator _validator;
    private readonly Mock<IReadOnlyRepository> _mockRORepo = new();
    private readonly Mock<IIdentityService> _mockIdentityService = new();
    private readonly Guid _validActivityId = Guid.NewGuid();
    private readonly Guid _validPersonId = Guid.NewGuid();
    private readonly Guid _validUserId = Guid.NewGuid();

    public UpdateActivityCommandValidatorTests()
    {
        _mockRORepo
            .Setup(x => x.ExistsAsync<Domain.Model.Activity>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockRORepo
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockRORepo
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockIdentityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new UpdateActivityCommandValidator(_mockRORepo.Object, _mockIdentityService.Object);
    }

    private UpdateActivityCommand CreateCommand(
        string? activityId = null,
        string? personId = null,
        string? userId = null,
        string occurredAt = "2025-11-01T21:37:00.000Z",
        int type = 1) =>
        new(
            activityId ?? _validActivityId.ToString(),
            personId ?? _validPersonId.ToString(),
            "Test value",
            "Test description",
            "Test location",
            occurredAt,
            "Test source",
            type,
            ["sport"],
            userId ?? _validUserId.ToString());

    [Fact]
    public async Task Validate_WhenAllDataIsValid_ShouldNotHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenActivityIdIsEmpty_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(activityId: ""),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId)
            .WithErrorMessage("ActivityId is required.");
        _mockRORepo.Verify(
            x => x.ExistsAsync<Domain.Model.Activity>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenActivityIdIsNotAGuid_ShouldHaveErrorAndStopChain()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(activityId: "not-a-guid"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId);
        _mockRORepo.Verify(
            x => x.ExistsAsync<Domain.Model.Activity>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenActivityDoesNotExist_ShouldHaveError()
    {
        _mockRORepo
            .Setup(x => x.ExistsAsync<Domain.Model.Activity>(_validActivityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            CreateCommand(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId)
            .WithErrorMessage($"Activity with the ID '{_validActivityId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenPersonIdIsEmpty_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(personId: ""),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId)
            .WithErrorMessage("PersonId is required.");
        _mockRORepo.Verify(
            x => x.ExistsAsync<Domain.Model.Person>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenPersonIdIsNotAGuid_ShouldHaveErrorAndStopChain()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(personId: "not-a-guid"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId);
        _mockRORepo.Verify(
            x => x.ExistsAsync<Domain.Model.Person>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenPersonDoesNotExist_ShouldHaveError()
    {
        _mockRORepo
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(_validPersonId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            CreateCommand(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId)
            .WithErrorMessage($"Person with the ID '{_validPersonId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenUserIdIsEmpty_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(userId: ""),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage("UserId is required.");
        _mockRORepo.Verify(
            x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenUserIdIsNotAGuid_ShouldHaveErrorAndStopChain()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(userId: "not-a-guid"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
        _mockRORepo.Verify(
            x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _mockIdentityService.Verify(
            x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenUserProfileCheckFails_ShouldHaveError()
    {
        _mockRORepo
            .Setup(x => x.ExistsAsync<User>(_validUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            CreateCommand(),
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
            CreateCommand(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage($"User identity with the ID '{_validUserId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenOccurredAtIsWhitespace_ShouldNotHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(occurredAt: " "),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveValidationErrorFor(x => x.OccurredAt);
    }

    [Fact]
    public async Task Validate_WhenOccurredAtIsInvalidDateFormat_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(occurredAt: "not-a-date"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.OccurredAt)
            .WithErrorMessage("Invalid date format for field 'Occurred At'. Expected format: yyyy-MM-ddTHH:mm:ss.fffZ");
    }

    [Fact]
    public async Task Validate_WhenOccurredAtIsValidDateFormat_ShouldNotHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(occurredAt: "2025-11-01T21:37:00.000Z"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveValidationErrorFor(x => x.OccurredAt);
    }

    [Fact]
    public async Task Validate_WhenTypeIsEmpty_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(type: 0),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Type)
            .WithErrorMessage("Type is required.");
    }

    [Fact]
    public async Task Validate_WhenTypeIsOutsideEnumRange_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(type: 100),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Type)
            .WithErrorMessage("'Type' must be a valid value for 'ActivityType'.");
    }

    [Fact]
    public async Task Validate_WhenAllDataIsValid_ShouldCallMockServicesOnce()
    {
        await _validator.TestValidateAsync(
            CreateCommand(),
            cancellationToken: TestContext.Current.CancellationToken);

        _mockRORepo.Verify(
            x => x.ExistsAsync<Domain.Model.Activity>(_validActivityId, It.IsAny<CancellationToken>()),
            Times.Once);
        _mockRORepo.Verify(
            x => x.ExistsAsync<Domain.Model.Person>(_validPersonId, It.IsAny<CancellationToken>()),
            Times.Once);
        _mockRORepo.Verify(
            x => x.ExistsAsync<User>(_validUserId, It.IsAny<CancellationToken>()),
            Times.Once);
        _mockIdentityService.Verify(
            x => x.ExistsAsync(_validUserId, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

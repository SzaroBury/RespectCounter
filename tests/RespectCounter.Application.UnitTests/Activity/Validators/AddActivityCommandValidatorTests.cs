using Moq;
using FluentValidation.TestHelper;
using RespectCounter.Application.Activity.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Activity.Commands;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Activity.Validators;

public class AddActivityCommandValidatorTests
{
    private readonly AddActivityCommandValidator _validator;
    private readonly Mock<IReadOnlyRepository> _mockRORepo = new();
    private readonly Mock<IIdentityService> _mockIdentityService = new();

    private readonly Guid ValidPersonId = Guid.NewGuid();
    private readonly Guid ValidUserId = Guid.NewGuid();

    public AddActivityCommandValidatorTests()
    {
        _mockRORepo
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockRORepo
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockIdentityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new AddActivityCommandValidator(_mockRORepo.Object, _mockIdentityService.Object);
    }

    [Fact]
    public async Task Validate_WhenAllDataIsValid_ShouldNotHaveValidationErrors()
    {
        //Should_VerifyEntityCheckerAndIdentityService_WereCalledOnceForValidData()
        // ARRANGE
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            1,
            ["sport", "politics"],
            ValidUserId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldNotHaveAnyValidationErrors();
        _mockRORepo.Verify(m => m.ExistsAsync<Domain.Model.Person>(ValidPersonId, It.IsAny<CancellationToken>()), Times.Once);
        _mockRORepo.Verify(m => m.ExistsAsync<User>(ValidUserId, It.IsAny<CancellationToken>()), Times.Once);
        _mockIdentityService.Verify(m => m.ExistsAsync(ValidUserId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Validate_WhenPersonIdIsEmptyGuid_ShouldHaveValidationError()
    {
        // ARRANGE
        var command = new AddActivityCommand(
            "",
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            1,
            ["sport", "politics"],
            ValidUserId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.PersonId)
            .WithErrorMessage("'personId' is required.");
    }

    [Fact]
    public async Task Validate_WhenPersonIdIsNotAGuid_ShouldHaveValidationError()
    {
        // ARRANGE
        var command = new AddActivityCommand(
            "asd",
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            1,
            ["sport", "politics"],
            ValidUserId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.PersonId)
            .WithErrorMessage("'personId' must be a valid GUID format.");
    }

    [Fact]
    public async Task Validate_WhenPersonDoesNotExist_ShouldHaveValidationError()
    {
        // ARRANGE
        var nonExistentPersonId = Guid.NewGuid();
        _mockRORepo
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(nonExistentPersonId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        var command = new AddActivityCommand(
            nonExistentPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            1,
            ["sport", "politics"],
            ValidUserId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.PersonId)
            .WithErrorMessage($"Person with the ID '{nonExistentPersonId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenUserIdIsEmpty_ShouldHaveValidationError()
    {
        // ARRANGE
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            1,
            ["sport", "politics"],
            ""
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage("'userId' is required.");
    }

    [Fact]
    public async Task Validate_WhenUserIdIsNotAGuid_ShouldHaveError()
    {
        // ARRANGE
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            1,
            ["sport", "politics"],
            "asd"
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage("'userId' must be a valid GUID format.");
    }

    [Fact]
    public async Task Validate_WhenUserIdentityCheckFails_ShouldHaveError()
    {
        // ARRANGE
        var nonExistentIdentityId = Guid.NewGuid();
        _mockIdentityService.Reset();
        _mockIdentityService
            .Setup(x => x.ExistsAsync(nonExistentIdentityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            1,
            ["sport", "politics"],
            nonExistentIdentityId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage($"User identity with the ID '{nonExistentIdentityId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenUserProfileCheckFails_ShouldHaveError()
    {
        // ARRANGE
        var nonExistentUserProfileId = Guid.NewGuid();
        _mockRORepo.Reset();
        _mockRORepo
            .Setup(x => x.ExistsAsync<User>(nonExistentUserProfileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            1,
            ["sport", "politics"],
            nonExistentUserProfileId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage($"User profile with the ID '{nonExistentUserProfileId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenOccurredAtIsEmpty_ShouldNotHaveValidationErrors()
    {
        // ARRANGE
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "",
            "test source",
            1,
            ["sport", "politics"],
            ValidUserId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldNotHaveValidationErrorFor(x => x.OccurredAt);
    }

    [Fact]
    public async Task Validate_WhenOccurredAtIsWhiteSpace_ShouldNotHaveValidationErrors()
    {
        // ARRANGE
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            " ",
            "test source",
            1,
            ["sport", "politics"],
            ValidUserId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldNotHaveValidationErrorFor(x => x.OccurredAt);
    }

    [Fact]
    public async Task Validate_WhenOccurredAtHasInvalidDateFormat_ShouldHaveValidationError()
    {
        // ARRANGE
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "asdT17:18:00",
            "test source",
            1,
            ["sport", "politics"],
            ValidUserId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.OccurredAt)
            .WithErrorMessage("Invalid date format for field 'occurredAt'. Expected format: yyyy-MM-ddTHH:mm:ss.fffZ");
    }

    [Fact]
    public async Task Validate_WhenTypeIsOutsideEnumRange_ShouldHaveError()
    {
        // ARRANGE
        var command = new AddActivityCommand(
            ValidPersonId.ToString(),
            "test value",
            "test description",
            "test location",
            "2025-10-14T17:18:00.000Z",
            "test source",
            10,
            ["sport", "politics"],
            ValidUserId.ToString()
        );

        // ACT
        var result = await _validator.TestValidateAsync(
            command,
            cancellationToken: TestContext.Current.CancellationToken);

        // ASSERT
        result.ShouldHaveValidationErrorFor(x => x.Type)
            .WithErrorMessage($"'type' must be a valid value for 'ActivityType'.");
    }
}
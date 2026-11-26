using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Activity.Queries;
using RespectCounter.Application.Activity.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Activity.Validators;

public class GetActivityByIdQueryValidatorTests
{
    private readonly GetActivityByIdQueryValidator _validator;
    private readonly Mock<IReadOnlyRepository> _mockRORepo = new();
    private readonly Mock<IIdentityService> _mockIdentityService = new();
    private readonly Guid _validActivityId = Guid.NewGuid();
    private readonly Guid _validUserId = Guid.NewGuid();

    public GetActivityByIdQueryValidatorTests()
    {
        _mockRORepo
            .Setup(x => x.ExistsAsync<Domain.Model.Activity>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockRORepo
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockIdentityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new GetActivityByIdQueryValidator(_mockRORepo.Object, _mockIdentityService.Object);
    }

    private GetActivityByIdQuery CreateQuery(string? activityId = null, string? userId = null) =>
        new(activityId ?? _validActivityId.ToString(), userId ?? _validUserId.ToString());

    [Fact]
    public async Task Validate_WhenAllDataIsValid_ShouldNotHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenActivityIdIsEmpty_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(activityId: ""),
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
            CreateQuery(activityId: "not-a-guid"),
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
            CreateQuery(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.ActivityId)
            .WithErrorMessage($"Activity with the ID '{_validActivityId}' not found.");
    }

    [Fact]
    public async Task Validate_WhenUserIdIsEmpty_ShouldHaveError()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(userId: ""),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
        _mockRORepo.Verify(
            x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenUserIdIsNotAGuid_ShouldHaveErrorAndStopChain()
    {
        var result = await _validator.TestValidateAsync(
            CreateQuery(userId: "not-a-guid"),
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

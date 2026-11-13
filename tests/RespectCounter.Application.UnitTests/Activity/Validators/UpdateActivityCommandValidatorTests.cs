using RespectCounter.Domain.Model;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Activity.Validators;
using Moq;

namespace RespectCounter.Application.UnitTests.Activity.Validators;

public class UpdateActivityCommandValidatorTests
{
    private readonly UpdateActivityCommandValidator _validator;
    private readonly Mock<IReadOnlyRepository> _mockRORepo = new();
    private readonly Mock<IIdentityService> _mockIdentityService = new();

    private readonly Guid ValidActivityId = Guid.NewGuid();
    private readonly Guid ValidUserId = Guid.NewGuid();

    public UpdateActivityCommandValidatorTests()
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

        _validator = new UpdateActivityCommandValidator(_mockRORepo.Object, _mockIdentityService.Object);
    }

    private void Should_NotHaveValidationErrors_When_AllDataIsValid() { }

    private void Should_HaveError_When_ActivityIdIsEmpty() { }
    private void Should_HaveErrorAndStopChain_When_ActivityIdIsNotAGuid() { }
    private void Should_HaveError_When_ActivityDoesNotExist() { }

    private void Should_HaveError_When_PersonIdIsEmpty() { }
    private void Should_HaveErrorAndStopChain_When_PersonIdIsNotAGuid() { }
    private void Should_HaveError_When_PersonDoesNotExist() { }

    private void Should_HaveError_When_UserIdIsEmpty() { }
    private void Should_HaveErrorAndStopChain_When_UserIdIsNotAGuid() { }
    private void Should_HaveError_When_UserProfileCheckFails() { }
    private void Should_HaveError_When_UserIdentityCheckFails() { }

    public void Should_NotValidateDate_When_OccurredAtIsWhitespace() { }
    public void Should_HaveError_When_OccurredAtIsInvalidDateFormat() { }
    public void Should_NotHaveError_When_OccurredAtIsValidDateFormat() { }

    public void Should_HaveError_When_TypeIsEmpty() { }
    public void Should_HaveError_When_TypeIsOutsideEnumRange() { }

    private void Should_VerifyMockServices_WereCalledOnceForValidData() { }
}
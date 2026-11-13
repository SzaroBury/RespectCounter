using RespectCounter.Domain.Model;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Activity.Validators;
using Moq;

namespace RespectCounter.Application.UnitTests.Activity.Validators;

public class HideActivityCommandValidatorTests
{
    private readonly HideActivityCommandValidator _validator;
    private readonly Mock<IReadOnlyRepository> _mockRORepository = new();
    private readonly Mock<IIdentityService> _mockIdentityService = new();

    private readonly Guid ValidActivityId = Guid.NewGuid();
    private readonly Guid ValidUserId = Guid.NewGuid();

    public HideActivityCommandValidatorTests()
    {
        _mockRORepository
            .Setup(x => x.ExistsAsync<Domain.Model.Activity>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockRORepository
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockIdentityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new HideActivityCommandValidator(_mockRORepository.Object, _mockIdentityService.Object);
    }

    public void Validate_WhenAllDataIsValid_ShouldNotHaveValidationErrors() { }
    public void Validate_WhenActivityIdIsEmpty_ShouldHaveError() { }
    public void Validate_WhenActivityIdIsNotAGuid_ShouldHaveErrorAndStopChain() { }
    public void Validate_WhenActivityDoesNotExist_ShouldHaveError() { }
    public void Validate_WhenUserIdIsEmpty_ShouldHaveError() { }
    public void Validate_WhenUserIdIsNotAGuid_ShouldHaveErrorAndStopChain() { }
    public void Validate_WhenUserProfileCheckFails_ShouldHaveError() { }
    public void Validate_WhenUserIdentityCheckFails_ShouldHaveError() { }
}
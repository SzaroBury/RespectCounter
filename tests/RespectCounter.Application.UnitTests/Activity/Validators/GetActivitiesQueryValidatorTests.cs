using RespectCounter.Domain.Model;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Activity.Validators;
using Moq;

namespace RespectCounter.Application.UnitTests.Activity.Validators;

public class GetActivitiesQueryValidatorTests
{
    private readonly GetActivitiesQueryValidator _validator;
    private readonly Mock<IReadOnlyRepository> _mockRORepository = new();
    private readonly Mock<IIdentityService> _mockIdentityService = new();

    private readonly Guid ValidPersonId = Guid.NewGuid();
    private readonly Guid ValidUserId = Guid.NewGuid();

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

    public void Validate_WhenAllDataIsValid_ShouldNotHaveValidationErrors() { }
    public void Validate_WhenAllOptionalFieldsAreEmpty_ShouldNotHaveValidationErrors() { }
    public void Validate_WhenPersonIdIsWhitespace_ShouldNotValidate() { }
    public void Validate_WhenOrderIsWhitespace_ShouldNotValidate() { }
    public void Validate_WhenUserIdIsWhitespace_ShouldNotValidate() { }
    public void Validate_WhenPersonIdIsNotAGuid_ShouldHaveErrorAndStopChain() { }
    public void Validate_WhenOrderIsOutsideEnumRange_ShouldHaveError() { }
    public void Validate_WhenUserIdIsNotAGuid_ShouldHaveErrorAndStopChain() { }
    public void Validate_WhenPersonDoesNotExist_ShouldHaveError() { }
    public void Validate_WhenUserProfileCheckFails_ShouldHaveError() { }
    public void Validate_WhenUserIdentityCheckFails_ShouldHaveError() { }
}
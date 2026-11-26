using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Person.Commands;
using RespectCounter.Application.Person.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Person.Validators;

public class VerifyPersonCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly VerifyPersonCommandValidator _validator;

    public VerifyPersonCommandValidatorTests()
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

        _validator = new VerifyPersonCommandValidator(_repository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Validate_WhenPersonAndUserExist_ShouldNotHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            new VerifyPersonCommand(Guid.NewGuid().ToString(), Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public async Task Validate_WhenPersonIdIsEmptyOrInvalid_ShouldHaveValidationError(string personId)
    {
        var result = await _validator.TestValidateAsync(
            new VerifyPersonCommand(personId, Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId);
        _repository.Verify(
            x => x.ExistsAsync<Domain.Model.Person>(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenPersonDoesNotExist_ShouldHaveValidationError()
    {
        var personId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(
                personId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new VerifyPersonCommand(personId.ToString(), Guid.NewGuid().ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId);
    }

    [Fact]
    public async Task Validate_WhenUserDoesNotExist_ShouldHaveValidationError()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new VerifyPersonCommand(Guid.NewGuid().ToString(), userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

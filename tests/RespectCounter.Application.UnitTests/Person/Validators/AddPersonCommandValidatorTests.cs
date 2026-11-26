using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Person.Commands;
using RespectCounter.Application.Person.Validators;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;

namespace RespectCounter.Application.UnitTests.Person.Validators;

public class AddPersonCommandValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddPersonCommandValidator _validator;

    public AddPersonCommandValidatorTests()
    {
        _repository
            .Setup(x => x.ExistsAsync<User>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new AddPersonCommandValidator(_repository.Object, _identityService.Object);
    }

    private static AddPersonCommand CreateCommand(
        string firstName = "Ada",
        string lastName = "Lovelace",
        string profession = "Mathematician",
        string nationality = "British",
        string? birthday = "1815-12-10",
        string? deathDate = null,
        IEnumerable<string>? tags = null,
        string? userId = null) =>
        new(
            firstName,
            lastName,
            "",
            profession,
            "",
            nationality,
            birthday,
            deathDate,
            tags ?? ["science"],
            userId ?? Guid.NewGuid().ToString());

    [Fact]
    public async Task Validate_WhenAllDataIsValid_ShouldNotHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenRequiredFieldsAreEmpty_ShouldHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(firstName: "", lastName: "", profession: "", nationality: ""),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.FirstName);
        result.ShouldHaveValidationErrorFor(x => x.LastName);
        result.ShouldHaveValidationErrorFor(x => x.Profession);
        result.ShouldHaveValidationErrorFor(x => x.Nationality);
    }

    [Fact]
    public async Task Validate_WhenTagsAreEmpty_ShouldHaveValidationError()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(tags: []),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Tags);
    }

    [Fact]
    public async Task Validate_WhenDatesAreInvalid_ShouldHaveValidationErrors()
    {
        var result = await _validator.TestValidateAsync(
            CreateCommand(birthday: "not-a-date", deathDate: "also-not-a-date"),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Birthday);
        result.ShouldHaveValidationErrorFor(x => x.DeathDate);
    }

    [Fact]
    public async Task Validate_WhenUserDoesNotExist_ShouldHaveValidationError()
    {
        var userId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            CreateCommand(userId: userId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }
}

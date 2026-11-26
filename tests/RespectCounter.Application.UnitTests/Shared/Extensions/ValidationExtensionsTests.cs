using FluentValidation;
using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.Extensions;
using RespectCounter.Domain.Enums;
using DomainPerson = RespectCounter.Domain.Model.Person;
using User = RespectCounter.Domain.Model.User;

namespace RespectCounter.Application.UnitTests.Shared.Extensions;

public class ValidationExtensionsTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly Mock<IIdentityService> _identityService = new();

    [Fact]
    public void MustBeAValidGuid_WhenValueIsValid_ShouldPass()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value).MustBeAValidGuid();

        var result = validator.TestValidate(new TestModel { Value = Guid.NewGuid().ToString() });

        result.ShouldNotHaveValidationErrorFor(x => x.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-guid")]
    public void MustBeAValidGuid_WhenValueIsNullOrInvalid_ShouldFail(string? value)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value).MustBeAValidGuid();

        var result = validator.TestValidate(new TestModel { Value = value });

        result.ShouldHaveValidationErrorFor(x => x.Value);
    }

    [Fact]
    public void MustBeAValidDate_WhenValueHasExpectedFormat_ShouldPass()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value).MustBeAValidDate();

        var result = validator.TestValidate(new TestModel { Value = "2025-10-14T17:18:00.000Z" });

        result.ShouldNotHaveValidationErrorFor(x => x.Value);
    }

    [Theory]
    [InlineData("2025-10-14")]
    [InlineData("not-a-date")]
    public void MustBeAValidDate_WhenValueHasUnexpectedFormat_ShouldFail(string value)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value).MustBeAValidDate();

        var result = validator.TestValidate(new TestModel { Value = value });

        result.ShouldHaveValidationErrorFor(x => x.Value);
    }

    [Fact]
    public void MustBeAValidDateOnly_WhenValueHasExpectedFormat_ShouldPass()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value).MustBeAValidDateOnly();

        var result = validator.TestValidate(new TestModel { Value = "1815-12-10" });

        result.ShouldNotHaveValidationErrorFor(x => x.Value);
    }

    [Theory]
    [InlineData("1815-12-10T00:00:00")]
    [InlineData("not-a-date")]
    public void MustBeAValidDateOnly_WhenValueHasUnexpectedFormat_ShouldFail(string value)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value).MustBeAValidDateOnly();

        var result = validator.TestValidate(new TestModel { Value = value });

        result.ShouldHaveValidationErrorFor(x => x.Value);
    }

    [Fact]
    public void MustBeAValidEnum_WhenIntegerValueIsDefined_ShouldPass()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Number).MustBeAValidEnum<TestModel, ActivityType>();

        var result = validator.TestValidate(new TestModel { Number = (int)ActivityType.Quote });

        result.ShouldNotHaveValidationErrorFor(x => x.Number);
    }

    [Fact]
    public void MustBeAValidEnum_WhenIntegerValueIsUndefined_ShouldFail()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Number).MustBeAValidEnum<TestModel, ActivityType>();

        var result = validator.TestValidate(new TestModel { Number = 100 });

        result.ShouldHaveValidationErrorFor(x => x.Number);
    }

    [Fact]
    public void MustBeAValidEnum_WhenStringValueIsDefined_ShouldPass()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value).MustBeAValidEnum<TestModel, ActivityType>();

        var result = validator.TestValidate(new TestModel { Value = nameof(ActivityType.Action) });

        result.ShouldNotHaveValidationErrorFor(x => x.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-enum")]
    public void MustBeAValidEnum_WhenStringValueIsUndefined_ShouldFail(string? value)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value).MustBeAValidEnum<TestModel, ActivityType>();

        var result = validator.TestValidate(new TestModel { Value = value });

        result.ShouldHaveValidationErrorFor(x => x.Value);
    }

    [Fact]
    public async Task MustBeAnExistingUserAsync_WhenProfileAndIdentityExist_ShouldPass()
    {
        var userId = Guid.NewGuid();
        _repository.Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService.Setup(x => x.ExistsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value)
            .MustBeAnExistingUserAsync(_repository.Object, _identityService.Object);

        var result = await validator.TestValidateAsync(
            new TestModel { Value = userId.ToString() },
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveValidationErrorFor(x => x.Value);
    }

    [Fact]
    public async Task MustBeAnExistingUserAsync_WhenProfileDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _repository.Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value)
            .MustBeAnExistingUserAsync(_repository.Object, _identityService.Object);

        var result = await validator.TestValidateAsync(
            new TestModel { Value = userId.ToString() },
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Value)
            .WithErrorMessage($"User profile with the ID '{userId}' not found.");
    }

    [Fact]
    public async Task MustBeAnExistingUserAsync_WhenIdentityDoesNotExist_ShouldFail()
    {
        var userId = Guid.NewGuid();
        _repository.Setup(x => x.ExistsAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _identityService.Setup(x => x.ExistsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value)
            .MustBeAnExistingUserAsync(_repository.Object, _identityService.Object);

        var result = await validator.TestValidateAsync(
            new TestModel { Value = userId.ToString() },
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Value)
            .WithErrorMessage($"User identity with the ID '{userId}' not found.");
    }

    [Fact]
    public async Task MustBeAnExistingEntityAsync_WhenEntityExists_ShouldPass()
    {
        var personId = Guid.NewGuid();
        _repository.Setup(x => x.ExistsAsync<DomainPerson>(personId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value)
            .MustBeAValidGuid()
            .MustBeAnExistingEntityAsync<TestModel, DomainPerson>(_repository.Object);

        var result = await validator.TestValidateAsync(
            new TestModel { Value = personId.ToString() },
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveValidationErrorFor(x => x.Value);
    }

    [Fact]
    public async Task MustBeAnExistingEntityAsync_WhenEntityDoesNotExist_ShouldFail()
    {
        var personId = Guid.NewGuid();
        _repository.Setup(x => x.ExistsAsync<DomainPerson>(personId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value)
            .MustBeAValidGuid()
            .MustBeAnExistingEntityAsync<TestModel, DomainPerson>(_repository.Object);

        var result = await validator.TestValidateAsync(
            new TestModel { Value = personId.ToString() },
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Value)
            .WithErrorMessage($"Person with the ID '{personId}' not found.");
    }

    [Fact]
    public async Task MustBeAnExistingEntityAsync_WhenIdIsInvalid_ShouldFailWithoutRepositoryLookup()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(x => x.Value)
            .MustBeAValidGuid()
            .MustBeAnExistingEntityAsync<TestModel, DomainPerson>(_repository.Object);

        var result = await validator.TestValidateAsync(
            new TestModel { Value = "not-a-guid" },
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.Value);
        _repository.Verify(
            x => x.ExistsAsync<DomainPerson>(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private sealed class TestModel
    {
        public string? Value { get; init; }
        public int Number { get; init; }
    }
}

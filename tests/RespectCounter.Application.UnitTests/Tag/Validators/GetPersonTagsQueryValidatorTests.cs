using FluentValidation.TestHelper;
using Moq;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Tag.Queries;
using RespectCounter.Application.Tag.Validators;

namespace RespectCounter.Application.UnitTests.Tag.Validators;

public class GetPersonTagsQueryValidatorTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly GetPersonTagsQueryValidator _validator;

    public GetPersonTagsQueryValidatorTests()
    {
        _repository
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _validator = new GetPersonTagsQueryValidator(_repository.Object);
    }

    [Fact]
    public async Task Validate_WhenPersonIdAndMinimumCountAreValid_ShouldPass()
    {
        var result = await _validator.TestValidateAsync(
            new GetPersonTagsQuery(Guid.NewGuid().ToString(), 0),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public async Task Validate_WhenPersonIdIsInvalidOrMissing_ShouldFail(string personId)
    {
        var result = await _validator.TestValidateAsync(
            new GetPersonTagsQuery(personId),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId);
        _repository.Verify(
            x => x.ExistsAsync<Domain.Model.Person>(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Validate_WhenPersonDoesNotExist_ShouldFail()
    {
        var personId = Guid.NewGuid();
        _repository
            .Setup(x => x.ExistsAsync<Domain.Model.Person>(
                personId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _validator.TestValidateAsync(
            new GetPersonTagsQuery(personId.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.PersonId);
    }

    [Fact]
    public async Task Validate_WhenMinimumCountIsInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new GetPersonTagsQuery(Guid.NewGuid().ToString(), -1),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.AtLeastCount);
    }
}

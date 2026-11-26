using FluentValidation.TestHelper;
using RespectCounter.Application.Tag.Queries;
using RespectCounter.Application.Tag.Validators;

namespace RespectCounter.Application.UnitTests.Tag.Validators;

public class GetTagsQueryValidatorTests
{
    private readonly GetTagsQueryValidator _validator = new();

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task Validate_WhenMinimumCountIsValid_ShouldPass(int minimumCount)
    {
        var result = await _validator.TestValidateAsync(
            new GetTagsQuery(minimumCount),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_WhenMinimumCountIsInvalid_ShouldFail()
    {
        var result = await _validator.TestValidateAsync(
            new GetTagsQuery(-1),
            cancellationToken: TestContext.Current.CancellationToken);

        result.ShouldHaveValidationErrorFor(x => x.AtLeastCount);
    }
}

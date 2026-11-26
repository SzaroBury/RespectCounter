using RespectCounter.Application.Shared.Enums;
using RespectCounter.Application.Shared.Extensions;
using RespectCounter.Domain.Enums;

namespace RespectCounter.Application.UnitTests.Shared.Extensions;

public class StringMappingExtensionsTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ToActivitySortByEnum_WhenInputIsNullOrWhitespace_ShouldReturnTrending(string? input)
    {
        Assert.Equal(ActivitySortBy.Trending, input.ToActivitySortByEnum());
    }

    [Fact]
    public void ToActivitySortByEnum_WhenInputIsValid_ShouldIgnoreCase()
    {
        Assert.Equal(ActivitySortBy.LatestAdded, "latestadded".ToActivitySortByEnum());
    }

    [Fact]
    public void ToActivitySortByEnum_WhenInputIsInvalid_ShouldThrowFormatException()
    {
        var exception = Assert.Throws<FormatException>(() => "invalid".ToActivitySortByEnum());

        Assert.Contains("Invalid order format", exception.Message);
        Assert.Contains(nameof(ActivitySortBy.LatestAdded), exception.Message);
    }

    [Fact]
    public void ToActivityTypeEnum_WhenInputIsValid_ShouldIgnoreCase()
    {
        Assert.Equal(ActivityType.Quote, "quote".ToActivityTypeEnum());
    }

    [Fact]
    public void ToActivityTypeEnum_WhenInputIsInvalid_ShouldThrowFormatException()
    {
        var exception = Assert.Throws<FormatException>(() => "invalid".ToActivityTypeEnum());

        Assert.Contains("Invalid order format", exception.Message);
        Assert.Contains(nameof(ActivityType.Action), exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ToPersonSortByEnum_WhenInputIsNullOrWhitespace_ShouldReturnTrending(string? input)
    {
        Assert.Equal(PersonSortBy.Trending, input.ToPersonSortByEnum());
    }

    [Fact]
    public void ToPersonSortByEnum_WhenInputIsInvalid_ShouldThrowFormatException()
    {
        var exception = Assert.Throws<FormatException>(() => "invalid".ToPersonSortByEnum());

        Assert.Contains("Invalid order format", exception.Message);
        Assert.Contains(nameof(PersonSortBy.Trending), exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ToCommentSortByEnum_WhenInputIsNullOrWhitespace_ShouldReturnMostRespected(string? input)
    {
        Assert.Equal(CommentSortBy.MostRespected, input.ToCommentSortByEnum());
    }

    [Fact]
    public void ToCommentSortByEnum_WhenInputIsInvalid_ShouldThrowFormatException()
    {
        var exception = Assert.Throws<FormatException>(() => "invalid".ToCommentSortByEnum());

        Assert.Contains("Invalid order format", exception.Message);
        Assert.Contains(nameof(CommentSortBy.MostRespected), exception.Message);
    }

    [Fact]
    public void ToDateTime_WhenInputIsValid_ShouldReturnParsedValue()
    {
        var result = "2025-11-01T21:37:00.000Z".ToDateTime();

        Assert.Equal(DateTime.Parse("2025-11-01T21:37:00.000Z").ToUniversalTime(), result.ToUniversalTime());
    }

    [Fact]
    public void ToDateTime_WhenInputIsInvalid_ShouldThrowFormatException()
    {
        var exception = Assert.Throws<FormatException>(() => "not-a-date".ToDateTime());

        Assert.Equal("Invalid DateTime format", exception.Message);
    }

    [Fact]
    public void ToDateOnly_WhenInputIsValid_ShouldReturnParsedValue()
    {
        Assert.Equal(new DateOnly(1815, 12, 10), "1815-12-10".ToDateOnly());
    }

    [Fact]
    public void ToDateOnly_WhenInputIsInvalid_ShouldThrowFormatException()
    {
        Assert.Throws<FormatException>(() => "not-a-date".ToDateOnly());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ToNullableDateTime_WhenInputIsNullOrWhitespace_ShouldReturnNull(string? input)
    {
        Assert.Null(input.ToNullableDateTime());
    }

    [Fact]
    public void ToNullableDateTime_WhenInputIsValid_ShouldReturnParsedValue()
    {
        var result = "2025-11-01T21:37:00.000Z".ToNullableDateTime();

        Assert.NotNull(result);
        Assert.Equal(DateTime.Parse("2025-11-01T21:37:00.000Z").ToUniversalTime(), result.Value.ToUniversalTime());
    }

    [Fact]
    public void ToNullableDateTime_WhenInputIsInvalid_ShouldReturnNull()
    {
        Assert.Null("not-a-date".ToNullableDateTime());
    }

    [Fact]
    public void ToGuid_WhenInputIsValid_ShouldReturnParsedValue()
    {
        var expected = Guid.NewGuid();

        Assert.Equal(expected, expected.ToString().ToGuid());
    }

    [Fact]
    public void ToGuid_WhenInputIsInvalid_ShouldThrowFormatException()
    {
        Assert.Throws<FormatException>(() => "not-a-guid".ToGuid());
    }

    [Fact]
    public void ToNullableGuid_WhenInputIsNull_ShouldReturnNull()
    {
        Assert.Null(((string?)null).ToNullableGuid());
    }

    [Fact]
    public void ToNullableGuid_WhenInputIsValid_ShouldReturnParsedValue()
    {
        var expected = Guid.NewGuid();

        Assert.Equal(expected, expected.ToString().ToNullableGuid());
    }

    [Fact]
    public void ToNullableGuid_WhenInputIsInvalid_ShouldReturnNull()
    {
        Assert.Null("not-a-guid".ToNullableGuid());
    }
}

using Moq;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Application.Tag.Queries;
using DomainTag = RespectCounter.Domain.Model.Tag;

namespace RespectCounter.Application.UnitTests.Tag.Queries;

public class GetPersonTagsQueryTests
{
    private readonly Mock<ITagRepository> _tagRepository = new();
    private readonly GetPersonTagsQueryHandler _handler;

    public GetPersonTagsQueryTests()
    {
        _handler = new GetPersonTagsQueryHandler(_tagRepository.Object);
    }

    [Fact]
    public async Task Handle_WhenPersonHasTags_ShouldReturnTagsMeetingMinimumCount()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var personId = Guid.NewGuid();
        var tags = new[]
        {
            new DomainTag { Name = "Sports" },
            new DomainTag { Name = "Music" }
        };
        _tagRepository
            .Setup(x => x.GetPersonTagsWithoutTrackingAsync(personId, 3, cancellationToken))
            .ReturnsAsync(tags);

        var result = (await _handler.Handle(
            new GetPersonTagsQuery(personId.ToString(), 3),
            cancellationToken)).ToArray();

        Assert.Collection(
            result,
            tag => Assert.Equal("Sports", tag.Name),
            tag => Assert.Equal("Music", tag.Name));
        _tagRepository.Verify(
            x => x.GetPersonTagsWithoutTrackingAsync(personId, 3, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPersonHasNoMatchingTags_ShouldReturnEmptyCollection()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var personId = Guid.NewGuid();
        _tagRepository
            .Setup(x => x.GetPersonTagsWithoutTrackingAsync(
                personId,
                1,
                cancellationToken))
            .ReturnsAsync(Array.Empty<DomainTag>());

        var result = await _handler.Handle(
            new GetPersonTagsQuery(personId.ToString()),
            cancellationToken);

        Assert.Empty(result);
    }
}

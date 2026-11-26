using Moq;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Tag.Queries;
using DomainTag = RespectCounter.Domain.Model.Tag;

namespace RespectCounter.Application.UnitTests.Tag.Queries;

public class GetSimpleTagsQueryTests
{
    private readonly Mock<ITagRepository> _tagRepository = new();
    private readonly GetSimpleTagsQueryHandler _handler;

    public GetSimpleTagsQueryTests()
    {
        _handler = new GetSimpleTagsQueryHandler(_tagRepository.Object);
    }

    [Fact]
    public async Task Handle_WhenTagsExist_ShouldReturnMappedSimpleTagDTOs()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var tags = new[]
        {
            new DomainTag { Name = "Sports" },
            new DomainTag { Name = "Music" }
        };
        _tagRepository
            .Setup(x => x.GetAllWithoutTrackingAsync(1, cancellationToken))
            .ReturnsAsync(tags);

        var result = (await _handler.Handle(new GetSimpleTagsQuery(), cancellationToken)).ToArray();

        Assert.Collection(
            result,
            tag =>
            {
                Assert.Equal(tags[0].Id.ToString(), tag.Id);
                Assert.Equal("Sports", tag.Name);
            },
            tag =>
            {
                Assert.Equal(tags[1].Id.ToString(), tag.Id);
                Assert.Equal("Music", tag.Name);
            });
        _tagRepository.Verify(
            x => x.GetAllWithoutTrackingAsync(1, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoTagsExist_ShouldReturnEmptyCollection()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        _tagRepository
            .Setup(x => x.GetAllWithoutTrackingAsync(1, cancellationToken))
            .ReturnsAsync(Array.Empty<DomainTag>());

        var result = await _handler.Handle(new GetSimpleTagsQuery(), cancellationToken);

        Assert.Empty(result);
    }
}

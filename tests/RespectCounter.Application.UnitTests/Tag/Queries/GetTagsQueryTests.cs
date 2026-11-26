using Moq;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Application.Tag.Queries;
using RespectCounter.Domain.Model;
using DomainTag = RespectCounter.Domain.Model.Tag;

namespace RespectCounter.Application.UnitTests.Tag.Queries;

public class GetTagsQueryTests
{
    private readonly Mock<ITagRepository> _tagRepository = new();
    private readonly GetTagsQueryHandler _handler;

    public GetTagsQueryTests()
    {
        _handler = new GetTagsQueryHandler(_tagRepository.Object);
    }

    [Fact]
    public async Task Handle_WhenTagsMeetMinimumCount_ShouldReturnMappedTagDTOs()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var tag = new DomainTag { Name = "Sports", Description = "Sports tag" };
        tag.Activities.Add(new ActivityTag());
        tag.Persons.Add(new PersonTag());
        _tagRepository
            .Setup(x => x.GetAllWithoutTrackingAsync(2, cancellationToken))
            .ReturnsAsync(new[] { tag });

        var result = await _handler.Handle(new GetTagsQuery(2), cancellationToken);

        Assert.Equal(
            new TagDTO("Sports", "Sports tag", 1, 1, 2),
            Assert.Single(result));
        _tagRepository.Verify(
            x => x.GetAllWithoutTrackingAsync(2, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoTagsMeetMinimumCount_ShouldReturnEmptyCollection()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        _tagRepository
            .Setup(x => x.GetAllWithoutTrackingAsync(4, cancellationToken))
            .ReturnsAsync(Array.Empty<DomainTag>());

        var result = await _handler.Handle(new GetTagsQuery(4), cancellationToken);

        Assert.Empty(result);
        _tagRepository.Verify(
            x => x.GetAllWithoutTrackingAsync(4, cancellationToken),
            Times.Once);
    }
}

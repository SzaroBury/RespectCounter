using Moq;
using RespectCounter.Application.Comment.Queries;
using RespectCounter.Application.Shared;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.Enums;
using RespectCounter.Domain.Enums;
using DomainComment = RespectCounter.Domain.Model.Comment;

namespace RespectCounter.Application.UnitTests.Comment.Queries;

public class GetCommentsForPersonQueryTests
{
    private readonly Mock<ICommentRepository> _commentRepository = new();
    private readonly GetCommentsForPersonQueryHandler _handler;

    public GetCommentsForPersonQueryTests()
    {
        _handler = new GetCommentsForPersonQueryHandler(_commentRepository.Object);
    }

    [Fact]
    public async Task Handle_WhenPersonHasComments_ShouldReturnPagedComments()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var personId = Guid.NewGuid();
        var comment = new DomainComment
        {
            PersonId = personId,
            Content = "Comment content"
        };
        var pagedComments = new PagedResult<DomainComment>
        {
            Items = [comment],
            TotalItems = 1,
            PageNumber = 1,
            PageSize = 10
        };
        _commentRepository
            .Setup(x => x.GetPagedCommentsForPersonAsync(
                personId,
                CommentSortBy.MostRespected,
                It.IsAny<IReadOnlyCollection<CommentStatus>>(),
                1,
                10,
                cancellationToken))
            .ReturnsAsync(pagedComments);

        var result = await _handler.Handle(
            new GetCommentsForPersonQuery(personId.ToString(), 1, 1, 10),
            cancellationToken);

        Assert.Equal(1, result.TotalItems);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal("Comment content", Assert.Single(result.Items).Content);
    }

    [Fact]
    public async Task Handle_WhenPersonHasNoComments_ShouldReturnEmptyPagedResult()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var personId = Guid.NewGuid();
        var emptyResult = new PagedResult<DomainComment>
        {
            Items = [],
            TotalItems = 0,
            PageNumber = 2,
            PageSize = 5
        };
        _commentRepository
            .Setup(x => x.GetPagedCommentsForPersonAsync(
                personId,
                CommentSortBy.MostRespected,
                It.IsAny<IReadOnlyCollection<CommentStatus>>(),
                2,
                5,
                cancellationToken))
            .ReturnsAsync(emptyResult);

        var result = await _handler.Handle(
            new GetCommentsForPersonQuery(personId.ToString(), 0, 2, 5),
            cancellationToken);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(5, result.PageSize);
    }

    [Fact]
    public async Task Handle_WhenQueryHasPagingAndSortOptions_ShouldPassThemToRepository()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var personId = Guid.NewGuid();
        var expectedStatuses = new[] { CommentStatus.Created, CommentStatus.Edited };
        _commentRepository
            .Setup(x => x.GetPagedCommentsForPersonAsync(
                personId,
                CommentSortBy.OldestAdded,
                It.Is<IReadOnlyCollection<CommentStatus>>(statuses =>
                    statuses.SequenceEqual(expectedStatuses)),
                3,
                15,
                cancellationToken))
            .ReturnsAsync(new PagedResult<DomainComment>
            {
                Items = [],
                PageNumber = 3,
                PageSize = 15
            });

        await _handler.Handle(
            new GetCommentsForPersonQuery(
                personId.ToString(),
                2,
                3,
                15,
                "OldestAdded"),
            cancellationToken);

        _commentRepository.Verify(
            x => x.GetPagedCommentsForPersonAsync(
                personId,
                CommentSortBy.OldestAdded,
                It.Is<IReadOnlyCollection<CommentStatus>>(statuses =>
                    statuses.SequenceEqual(expectedStatuses)),
                3,
                15,
                cancellationToken),
            Times.Once);
    }
}

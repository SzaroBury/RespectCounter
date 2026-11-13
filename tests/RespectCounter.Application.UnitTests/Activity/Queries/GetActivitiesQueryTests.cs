using Moq;
using RespectCounter.Domain.Model;
using RespectCounter.Domain.Enums;
using RespectCounter.Application.Activity.Queries;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.Enums;
using RespectCounter.Application.Shared.DTOs;
using DomainActivity = RespectCounter.Domain.Model.Activity;
using RespectCounter.Application.Shared;

namespace RespectCounter.Application.UnitTests.Activity.Queries;

public class GetActivitiesQueryTests
{
    private readonly Mock<IActivityRepository> _mockRepository = new();
    private readonly GetActivitiesQueryHandler _handler;
    private readonly List<DomainActivity> _testActivities;

    private readonly Guid ValidPersonId = Guid.NewGuid();
    private readonly Guid ValidUserId = Guid.NewGuid();

    public GetActivitiesQueryTests()
    {
        _testActivities = 
        [
            new DomainActivity(new User(), DateTime.UtcNow) { PersonId = ValidPersonId, Status = ActivityStatus.Verified },
            new DomainActivity(new User(), DateTime.UtcNow) { PersonId = Guid.NewGuid(), Status = ActivityStatus.NotVerified }
        ];

        _mockRepository
            .Setup(m => m.FindPagedResultAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<ActivitySortBy>(),
                It.IsAny<IEnumerable<ActivityStatus>>(),
                It.IsAny<ActivityType?>(),
                It.IsAny<string>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<Guid?>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(new PagedResult<DomainActivity>
            {
                Items = _testActivities,
                TotalItems = _testActivities.Count,
                PageNumber = 1,
                PageSize = 10
            });

        _handler = new GetActivitiesQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_WhenGivenNoFilters_ShouldReturnMappedPagedResult()
    {
        // ARRANGE
        var query = new GetActivitiesQuery(
            Search: "", 
            PersonId: null, 
            Type: null, 
            Tags: null, 
            Status: null, 
            Order: null, 
            Page: 1, 
            PageSize: 10, 
            UserId: null,
            CurrentUserId: null
        );


        // ACT
        var result = await _handler.Handle(query, CancellationToken.None);

        // ASSERT
        Assert.IsType<PagedResult<ActivityDTO>>(result);
        Assert.NotNull(result);
        _mockRepository.Verify(m => m.FindPagedResultAsync(
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<ActivitySortBy>(),
            It.IsAny<IEnumerable<ActivityStatus>>(),
            It.IsAny<ActivityType?>(),
            It.IsAny<string>(),
            It.IsAny<IEnumerable<string>>(),
            It.IsAny<Guid?>(),
            It.IsAny<Guid?>(),
            It.IsAny<CancellationToken>())
        );
    }

    [Fact]
    public async Task Handle_WhenStatusIsNull_ShouldUsesDefaultVerifiedAndNotVerified()
    {
        // ARRANGE
        var query = new GetActivitiesQuery(
            Search: "", 
            PersonId: null, 
            Type: null, 
            Tags: null, 
            Status: null, 
            Order: null, 
            Page: 1, 
            PageSize: 10, 
            UserId: null,
            CurrentUserId: null
        );

        // ACT
        var result = await _handler.Handle(query, CancellationToken.None);

        // ASSERT
        Assert.NotNull(result);
        Assert.IsType<PagedResult<ActivityDTO>>(result);
        _mockRepository.Verify(m => m.FindPagedResultAsync(
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<ActivitySortBy>(),
            It.Is<IEnumerable<ActivityStatus>>(s => s != null 
                && s.SequenceEqual(new[] { ActivityStatus.Verified, ActivityStatus.NotVerified })),
            It.IsAny<ActivityType?>(),
            It.IsAny<string>(),
            It.IsAny<IEnumerable<string>>(),
            It.IsAny<Guid?>(),
            It.IsAny<Guid?>(),
            It.IsAny<CancellationToken>())
        );
    }

    [Fact]
    public async Task Handle_WhenNormalizesInput_ShouldSearchTypeTagsAndPassesToRepository()
    {
        // ARRANGE
        var query = new GetActivitiesQuery(
            Search: "  TEST  ",
            PersonId: null,
            Type: "Action",
            Tags: ["  tagOne  ", "tagtwo  ", "  TAGTHREE"],
            Status: null,
            Order: "LatestAdded",
            Page: 1,
            PageSize: 10,
            UserId: null,
            CurrentUserId: null
        );

        // ACT
        await _handler.Handle(query, CancellationToken.None);

        // ASSERT
        _mockRepository.Verify(m => m.FindPagedResultAsync(
            1,
            10,
            ActivitySortBy.LatestAdded,
            new List<ActivityStatus> { ActivityStatus.Verified, ActivityStatus.NotVerified },
            ActivityType.Action,
            "test",
            It.Is<IEnumerable<string>>(tags => tags != null 
                && tags.SequenceEqual(new[] { "tagone", "tagtwo", "tagthree" })),
            null,
            null,
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public async Task Handle_PassesPagingAndSortParameters()
    {
        // ARRANGE
        var query = new GetActivitiesQuery(
            Search: "",
            PersonId: null,
            Type: null,
            Tags: null,
            Status: null,
            Order: "LatestAdded",
            Page: 3,
            PageSize: 25,
            UserId: null,
            CurrentUserId: null
        );

        // ACT
        await _handler.Handle(query, CancellationToken.None);

        // ASSERT
        _mockRepository.Verify(m => m.FindPagedResultAsync(
            3,
            25,
            ActivitySortBy.LatestAdded,
            new List<ActivityStatus> { ActivityStatus.Verified, ActivityStatus.NotVerified },
            null,
            "",
            null,
            null,
            null,
            CancellationToken.None
        ), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRepositoryReturnsEmpty_ShouldReturnEmptyPagedResult()
    {
        // ARRANGE
        var mockRepository = new Mock<IActivityRepository>();
        mockRepository
            .Setup(m => m.FindPagedResultAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<ActivitySortBy>(),
                It.IsAny<IEnumerable<ActivityStatus>>(),
                It.IsAny<ActivityType?>(),
                It.IsAny<string>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<Guid?>(),
                It.IsAny<Guid?>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(new PagedResult<DomainActivity>
            {
                Items = new List<DomainActivity>(),
                TotalItems = 0,
                PageNumber = 1,
                PageSize = 10
            });
        var handler = new GetActivitiesQueryHandler(mockRepository.Object);
        var query = new GetActivitiesQuery(
            Search: "",
            PersonId: null,
            Type: null,
            Tags: null,
            Status: null,
            Order: null,
            Page: 1,
            PageSize: 10,
            UserId: null,
            CurrentUserId: null
        );

        // ACT
        var result = await handler.Handle(query, CancellationToken.None);

        // ASSERT
        Assert.NotNull(result);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
    }
}
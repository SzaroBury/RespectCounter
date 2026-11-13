using Moq;
using RespectCounter.Domain.Model;
using RespectCounter.Domain.Enums;
using RespectCounter.Application.Activity.Queries;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Application.Shared.Contracts;
using DomainActivity = RespectCounter.Domain.Model.Activity;

namespace RespectCounter.Application.UnitTests.Activity.Queries;

public class GetActivityByIdQueryTests
{
    private readonly Mock<IActivityRepository> _mockRepository = new();
    private readonly GetActivityByIdQueryHandler _handler;
    private readonly DomainActivity _testActivity;

    private readonly Guid ValidPersonId = Guid.NewGuid();
    private readonly Guid ValidUserId = Guid.NewGuid();

    public GetActivityByIdQueryTests()
    {
        var testUser = new User() { Id = ValidUserId };
        _testActivity = new DomainActivity(testUser, DateTime.UtcNow) 
        { 
            Value = "Test value",
            Description = "Test description",
            Status = ActivityStatus.Verified,
            PersonId = ValidPersonId,
            Comments = [], 
            Reactions = [],
            Tags = [],
            CreatedBy = testUser,
            LastUpdatedBy = testUser
        };
        var testReaction = new ActivityReaction(_testActivity, ReactionType.Like, testUser, DateTime.UtcNow);

        _mockRepository
            .Setup(r => r.FindByIdAsync(_testActivity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_testActivity);

        _mockRepository
            .Setup(r => r.FindByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainActivity?) null);

        _handler = new GetActivityByIdQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_WhenActivityExists_ReturnsMappedActivityDTO()
    {
        //ARRANGE
        var query = new GetActivityByIdQuery(_testActivity.Id.ToString(), null);

        //ACT
        var result = await _handler.Handle(query, CancellationToken.None);

        //ARRANGE
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);
        _mockRepository.Verify(
            m => m.FindByIdAsync(_testActivity.Id, It.IsAny<CancellationToken>()), 
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WhenActivityExistsAndUserIdIsEmpty_ShouldReturnActivityDTO()
    {
        //ARRANGE
        var query = new GetActivityByIdQuery(_testActivity.Id.ToString(), "");

        //ACT
        var result = await _handler.Handle(query, CancellationToken.None);

        //ARRANGE
        Assert.NotNull(result);
        Assert.IsType<ActivityDTO>(result);
        _mockRepository.Verify(
            m => m.FindByIdAsync(_testActivity.Id, CancellationToken.None), 
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WhenActivityDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        //ARRANGE
        var query = new GetActivityByIdQuery(Guid.Empty.ToString(), "");

        //ACT
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _handler.Handle(query, CancellationToken.None)
        );

        //ARRANGE
        Assert.NotNull(exception);
        Assert.Equal("The activity was not found. Please enter Id of an existing activity.", exception.Message);
        _mockRepository.Verify(
            m => m.FindByIdAsync(Guid.Empty, CancellationToken.None), 
            Times.Once
        );
    }
}
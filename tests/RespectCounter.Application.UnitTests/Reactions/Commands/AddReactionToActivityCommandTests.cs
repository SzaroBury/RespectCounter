using Moq;
using RespectCounter.Application.Reactions.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using DomainActivity = RespectCounter.Domain.Model.Activity;

namespace RespectCounter.Application.UnitTests.Reactions.Commands;

public class AddReactionToActivityCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<IActivityRepository> _activityRepository = new();
    private readonly Mock<IReactionRepository> _reactionRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddReactionToActivityCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainActivity _activity;

    public AddReactionToActivityCommandTests()
    {
        _activity = new DomainActivity(_user, DateTime.UtcNow);

        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _activityRepository
            .Setup(x => x.FindByIdAsync(_activity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_activity);
        _reactionRepository
            .Setup(x => x.TryGetCurrentUserReactionForActivityAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ActivityReaction?)null);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddReactionToActivityCommandHandler(
            _readOnlyRepository.Object,
            _activityRepository.Object,
            _reactionRepository.Object,
            _unitOfWork.Object,
            _identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenActivityAndUserExist_ShouldReturnUpdatedReactionCount()
    {
        var result = await _handler.Handle(
            new AddReactionToActivityCommand(
                _activity.Id.ToString(),
                (int)ReactionType.Like,
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal((int)ReactionType.Like, result);
        Assert.Single(_activity.Reactions);
        Assert.Equal(ReactionType.Like, _activity.Reactions.Single().ReactionType);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenActivityDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _activityRepository
            .Setup(x => x.FindByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainActivity?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddReactionToActivityCommand(
                    Guid.Empty.ToString(),
                    (int)ReactionType.Like,
                    _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddReactionToActivityCommand(
                    _activity.Id.ToString(),
                    (int)ReactionType.Like,
                    Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _activityRepository.Verify(
            x => x.FindByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserAlreadyReacted_ShouldUpdateReactionAndReturnNewCount()
    {
        var reaction = new ActivityReaction(_activity, ReactionType.Like, _user, DateTime.UtcNow);
        _activity.Reactions.Add(reaction);
        _reactionRepository
            .Setup(x => x.TryGetCurrentUserReactionForActivityAsync(
                _activity.Id,
                _user.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(reaction);

        var result = await _handler.Handle(
            new AddReactionToActivityCommand(
                _activity.Id.ToString(),
                (int)ReactionType.Love,
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal((int)ReactionType.Love, result);
        Assert.Equal(ReactionType.Love, reaction.ReactionType);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

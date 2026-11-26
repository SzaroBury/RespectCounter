using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainActivity = RespectCounter.Domain.Model.Activity;

namespace RespectCounter.Application.UnitTests.Comment.Commands;

public class AddCommentToActivityCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<IActivityRepository> _activityRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AddCommentToActivityCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainActivity _activity;

    public AddCommentToActivityCommandTests()
    {
        _activity = new DomainActivity(_user, DateTime.UtcNow) { Value = "Test activity" };
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _activityRepository
            .Setup(x => x.FindByIdAsync(_activity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_activity);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddCommentToActivityCommandHandler(
            _readOnlyRepository.Object,
            _activityRepository.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenCommandIsValid_ShouldReturnResultAndCommitChanges()
    {
        var result = await _handler.Handle(
            new AddCommentToActivityCommand(
                _activity.Id.ToString(),
                "A comment",
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        var comment = Assert.Single(_activity.Comments);
        Assert.Equal("A comment", comment.Content);
        Assert.Equal(_activity.Id, comment.ActivityId);
        Assert.Equal(1, result.CommentsCount);
        _activityRepository.Verify(x => x.Update(_activity), Times.Once);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenActivityDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        _activityRepository
            .Setup(x => x.FindByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainActivity?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(
                new AddCommentToActivityCommand(
                    Guid.Empty.ToString(),
                    "A comment",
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
                new AddCommentToActivityCommand(
                    _activity.Id.ToString(),
                    "A comment",
                    Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _activityRepository.Verify(
            x => x.FindByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

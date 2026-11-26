using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using DomainComment = RespectCounter.Domain.Model.Comment;

namespace RespectCounter.Application.UnitTests.Comment.Commands;

public class HideCommentCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<ICommentRepository> _commentRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly HideCommentCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainComment _comment;

    public HideCommentCommandTests()
    {
        _comment = new DomainComment(_user, DateTime.UtcNow) { Content = "A comment" };
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _commentRepository
            .Setup(x => x.GetCommentByIdAsync(_comment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_comment);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new HideCommentCommandHandler(
            _readOnlyRepository.Object,
            _commentRepository.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenCommentAndUserExist_ShouldReturnCommentDTO()
    {
        var result = await _handler.Handle(
            new HideCommentCommand(_comment.Id.ToString(), _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal(_comment.Id.ToString(), result.Id);
        Assert.Equal((int)CommentStatus.Hidden, result.Status);
        Assert.Equal(CommentStatus.Hidden, _comment.Status);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCommentDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _commentRepository
            .Setup(x => x.GetCommentByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainComment)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new HideCommentCommand(Guid.Empty.ToString(), _user.Id.ToString()),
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
                new HideCommentCommand(_comment.Id.ToString(), Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _commentRepository.Verify(
            x => x.GetCommentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCommandFails_ShouldNotCommitChanges()
    {
        _commentRepository
            .Setup(x => x.GetCommentByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainComment)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new HideCommentCommand(Guid.Empty.ToString(), _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}

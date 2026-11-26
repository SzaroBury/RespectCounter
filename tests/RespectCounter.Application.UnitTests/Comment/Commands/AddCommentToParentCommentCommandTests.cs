using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainComment = RespectCounter.Domain.Model.Comment;

namespace RespectCounter.Application.UnitTests.Comment.Commands;

public class AddCommentToParentCommentCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<ICommentRepository> _commentRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AddCommentToParentCommentCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainComment _parentComment;

    public AddCommentToParentCommentCommandTests()
    {
        _parentComment = new DomainComment(_user, DateTime.UtcNow) { Content = "Parent" };
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _commentRepository
            .Setup(x => x.GetCommentByIdAsync(_parentComment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_parentComment);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddCommentToParentCommentCommandHandler(
            _readOnlyRepository.Object,
            _commentRepository.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenCommandIsValid_ShouldReturnResultAndCommitChanges()
    {
        DomainComment? addedComment = null;
        _commentRepository
            .Setup(x => x.AddComment(It.IsAny<DomainComment>()))
            .Callback<DomainComment>(comment => addedComment = comment);

        var result = await _handler.Handle(
            new AddCommentToParentCommentCommand(
                _parentComment.Id.ToString(),
                "A reply",
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.NotNull(addedComment);
        Assert.Equal("A reply", result.Content);
        Assert.Equal(_parentComment.Id.ToString(), result.ParentId);
        Assert.Equal(_user.Id.ToString(), result.CreatedById);
        _commentRepository.Verify(x => x.AddComment(It.IsAny<DomainComment>()), Times.Once);
        _commentRepository.Verify(
            x => x.UpdateAncestorsCountsDirectAsync(
                _parentComment.Id,
                It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(x => x.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenParentCommentDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        _commentRepository
            .Setup(x => x.GetCommentByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainComment)null!);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(
                new AddCommentToParentCommentCommand(
                    Guid.Empty.ToString(),
                    "A reply",
                    _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddCommentToParentCommentCommand(
                    _parentComment.Id.ToString(),
                    "A reply",
                    Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _commentRepository.Verify(
            x => x.GetCommentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

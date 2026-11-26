using Moq;
using RespectCounter.Application.Reactions.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using DomainComment = RespectCounter.Domain.Model.Comment;

namespace RespectCounter.Application.UnitTests.Reactions.Commands;

public class AddReactionToCommentCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<ICommentRepository> _commentRepository = new();
    private readonly Mock<IReactionRepository> _reactionRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddReactionToCommentCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainComment _comment;

    public AddReactionToCommentCommandTests()
    {
        _comment = new DomainComment(_user, DateTime.UtcNow);

        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _commentRepository
            .Setup(x => x.GetCommentByIdAsync(_comment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_comment);
        _reactionRepository
            .Setup(x => x.TryGetCurrentUserReactionForCommentAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((CommentReaction?)null);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddReactionToCommentCommandHandler(
            _readOnlyRepository.Object,
            _commentRepository.Object,
            _reactionRepository.Object,
            _unitOfWork.Object,
            _identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenCommentAndUserExist_ShouldReturnUpdatedReactionCount()
    {
        var result = await _handler.Handle(
            new AddReactionToCommentCommand(
                _comment.Id.ToString(),
                (int)ReactionType.Like,
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal((int)ReactionType.Like, result);
        Assert.Single(_comment.Reactions);
        Assert.Equal(ReactionType.Like, _comment.Reactions.Single().ReactionType);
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
                new AddReactionToCommentCommand(
                    Guid.Empty.ToString(),
                    (int)ReactionType.Like,
                    _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenReactionTypeIsInvalid_ShouldThrowArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _handler.Handle(
                new AddReactionToCommentCommand(
                    _comment.Id.ToString(),
                    999,
                    _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _reactionRepository.Verify(
            x => x.TryGetCurrentUserReactionForCommentAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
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
                new AddReactionToCommentCommand(
                    _comment.Id.ToString(),
                    (int)ReactionType.Like,
                    Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _commentRepository.Verify(
            x => x.GetCommentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserAlreadyReacted_ShouldUpdateReactionAndReturnNewCount()
    {
        var reaction = new CommentReaction(_comment, ReactionType.Like, _user, DateTime.UtcNow);
        _comment.Reactions.Add(reaction);
        _reactionRepository
            .Setup(x => x.TryGetCurrentUserReactionForCommentAsync(
                _comment.Id,
                _user.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(reaction);

        var result = await _handler.Handle(
            new AddReactionToCommentCommand(
                _comment.Id.ToString(),
                (int)ReactionType.Love,
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal((int)ReactionType.Love, result);
        Assert.Equal(ReactionType.Love, reaction.ReactionType);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

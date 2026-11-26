using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainComment = RespectCounter.Domain.Model.Comment;

namespace RespectCounter.Application.UnitTests.Comment.Commands;

public class UpdateCommentCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<ICommentRepository> _commentRepository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateCommentCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainComment _comment;

    public UpdateCommentCommandTests()
    {
        _comment = new DomainComment(_user, DateTime.UtcNow) { Content = "Old content" };
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _commentRepository
            .Setup(x => x.GetCommentByIdAsync(_comment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_comment);
        _identityService
            .Setup(x => x.IsInRoleAsync(
                _user.Id,
                "Admin",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new UpdateCommentCommandHandler(
            _readOnlyRepository.Object,
            _commentRepository.Object,
            _identityService.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenAuthorUpdatesComment_ShouldReturnUpdatedCommentDTO()
    {
        var result = await _handler.Handle(
            new UpdateCommentCommand(_comment.Id.ToString(), "Updated content", _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal("Updated content", result.Content);
        Assert.Equal("Updated content", _comment.Content);
        _identityService.Verify(
            x => x.IsInRoleAsync(_user.Id, "Admin", It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCommentDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        _commentRepository
            .Setup(x => x.GetCommentByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainComment)null!);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(
                new UpdateCommentCommand(Guid.Empty.ToString(), "Updated content", _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        _identityService.Verify(
            x => x.IsInRoleAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserIsNotCommentAuthor_ShouldThrowUnauthorizedAccessException()
    {
        var userId = Guid.NewGuid();
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User(DateTime.UtcNow));
        _identityService
            .Setup(x => x.IsInRoleAsync(userId, "Admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _handler.Handle(
                new UpdateCommentCommand(_comment.Id.ToString(), "Unauthorized update", userId.ToString()),
                TestContext.Current.CancellationToken));

        Assert.Equal("Old content", _comment.Content);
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
                new UpdateCommentCommand(_comment.Id.ToString(), "Updated content", Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _commentRepository.Verify(
            x => x.GetCommentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

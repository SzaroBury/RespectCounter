using Moq;
using RespectCounter.Application.Reactions.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;

namespace RespectCounter.Application.UnitTests.Reactions.Commands;

public class AddReactionToPersonCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<IPersonRepository> _personRepository = new();
    private readonly Mock<IReactionRepository> _reactionRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddReactionToPersonCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainPerson _person;

    public AddReactionToPersonCommandTests()
    {
        _person = new DomainPerson(_user, DateTime.UtcNow);

        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _personRepository
            .Setup(x => x.GetByIdAsync(_person.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_person);
        _reactionRepository
            .Setup(x => x.TryGetCurrentUserReactionForPersonAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((PersonReaction?)null);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddReactionToPersonCommandHandler(
            _readOnlyRepository.Object,
            _personRepository.Object,
            _reactionRepository.Object,
            _unitOfWork.Object,
            _identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenPersonAndUserExist_ShouldReturnUpdatedReactionCount()
    {
        var result = await _handler.Handle(
            new AddReactionToPersonCommand(
                _person.Id.ToString(),
                (int)ReactionType.Like,
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal((int)ReactionType.Like, result);
        Assert.Single(_person.Reactions);
        Assert.Equal(ReactionType.Like, _person.Reactions.Single().ReactionType);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPersonDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _personRepository
            .Setup(x => x.GetByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainPerson)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddReactionToPersonCommand(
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
                new AddReactionToPersonCommand(
                    _person.Id.ToString(),
                    (int)ReactionType.Like,
                    Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _personRepository.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserAlreadyReacted_ShouldUpdateReactionAndReturnNewCount()
    {
        var reaction = new PersonReaction(_person, ReactionType.Like, _user, DateTime.UtcNow);
        _person.Reactions.Add(reaction);
        _reactionRepository
            .Setup(x => x.TryGetCurrentUserReactionForPersonAsync(
                _person.Id,
                _user.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(reaction);

        var result = await _handler.Handle(
            new AddReactionToPersonCommand(
                _person.Id.ToString(),
                (int)ReactionType.Love,
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal((int)ReactionType.Love, result);
        Assert.Equal(ReactionType.Love, reaction.ReactionType);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

using Moq;
using RespectCounter.Application.Comment.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;

namespace RespectCounter.Application.UnitTests.Comment.Commands;

public class AddCommentToPersonCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<IPersonRepository> _personRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AddCommentToPersonCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainPerson _person;

    public AddCommentToPersonCommandTests()
    {
        _person = new DomainPerson(_user, DateTime.UtcNow)
        {
            FirstName = "Test",
            LastName = "Person"
        };
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _personRepository
            .Setup(x => x.GetByIdAsync(_person.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_person);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddCommentToPersonCommandHandler(
            _readOnlyRepository.Object,
            _personRepository.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenCommandIsValid_ShouldReturnResultAndCommitChanges()
    {
        var result = await _handler.Handle(
            new AddCommentToPersonCommand(
                _person.Id.ToString(),
                "A comment",
                _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal("A comment", result.Content);
        Assert.Equal(_person.Id.ToString(), result.PersonId);
        Assert.Single(_person.Comments);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPersonDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        _personRepository
            .Setup(x => x.GetByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainPerson)null!);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(
                new AddCommentToPersonCommand(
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
                new AddCommentToPersonCommand(
                    _person.Id.ToString(),
                    "A comment",
                    Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _personRepository.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

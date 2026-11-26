using Moq;
using RespectCounter.Application.Person.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;

namespace RespectCounter.Application.UnitTests.Person.Commands;

public class VerifyPersonCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<IPersonRepository> _personRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly VerifyPersonCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainPerson _person;

    public VerifyPersonCommandTests()
    {
        _person = new DomainPerson(_user, DateTime.UtcNow)
        {
            FirstName = "Ada",
            LastName = "Lovelace"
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

        _handler = new VerifyPersonCommandHandler(
            _readOnlyRepository.Object,
            _personRepository.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenPersonAndUserExist_ShouldReturnVerifiedPersonDTO()
    {
        var result = await _handler.Handle(
            new VerifyPersonCommand(_person.Id.ToString(), _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal(_person.Id.ToString(), result.Id);
        Assert.Equal(PersonStatus.Verified.ToString(), result.Status);
        Assert.Equal(PersonStatus.Verified, _person.Status);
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
                new VerifyPersonCommand(Guid.Empty.ToString(), _user.Id.ToString()),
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
                new VerifyPersonCommand(_person.Id.ToString(), Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _personRepository.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenCommandFails_ShouldNotCommitChanges()
    {
        _personRepository
            .Setup(x => x.GetByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainPerson)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new VerifyPersonCommand(Guid.Empty.ToString(), _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}

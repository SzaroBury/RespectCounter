using Moq;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Tag.Commands;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;
using DomainTag = RespectCounter.Domain.Model.Tag;

namespace RespectCounter.Application.UnitTests.Tag.Commands;

public class AddTagToPersonCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<IPersonRepository> _personRepository = new();
    private readonly Mock<ITagRepository> _tagRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AddTagToPersonCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainPerson _person;
    private readonly DomainTag _tag = new() { Name = "Sports", Description = "Sports tag" };

    public AddTagToPersonCommandTests()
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
        _tagRepository
            .Setup(x => x.GetByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainTag)null!);
        _tagRepository
            .Setup(x => x.GetByNameAsync("sports", It.IsAny<CancellationToken>()))
            .ReturnsAsync(_tag);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddTagToPersonCommandHandler(
            _readOnlyRepository.Object,
            _personRepository.Object,
            _tagRepository.Object,
            _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenTagIsAdded_ShouldReturnUpdatedPersonDTO()
    {
        var result = await _handler.Handle(
            new AddTagToPersonCommand(_person.Id.ToString(), "Sports", _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        var personTag = Assert.Single(_person.Tags);
        Assert.Equal("Sports", result.Tags.Single().Name);
        Assert.Same(_tag, personTag.Tag);
        _tagRepository.Verify(x => x.AddTag(It.IsAny<DomainTag>()), Times.Never);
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
                new AddTagToPersonCommand(Guid.Empty.ToString(), "Sports", _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenTagIsAlreadyAssociated_ShouldThrowInvalidOperationException()
    {
        _person.Tags.Add(new PersonTag(_person, _tag, _user, DateTime.UtcNow));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddTagToPersonCommand(_person.Id.ToString(), "Sports", _user.Id.ToString()),
                TestContext.Current.CancellationToken));

        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                new AddTagToPersonCommand(_person.Id.ToString(), "Sports", Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _personRepository.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenTagDoesNotExist_ShouldCreateAndAssociateTag()
    {
        var result = await _handler.Handle(
            new AddTagToPersonCommand(_person.Id.ToString(), "New tag", _user.Id.ToString()),
            TestContext.Current.CancellationToken);

        Assert.Equal("New tag", result.Tags.Single().Name);
        _tagRepository.Verify(
            x => x.AddTag(It.Is<DomainTag>(tag => tag.Name == "New tag")),
            Times.Once);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

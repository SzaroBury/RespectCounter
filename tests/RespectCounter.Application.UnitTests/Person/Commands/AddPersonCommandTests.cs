using Moq;
using RespectCounter.Application.Person.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;
using DomainTag = RespectCounter.Domain.Model.Tag;

namespace RespectCounter.Application.UnitTests.Person.Commands;

public class AddPersonCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<ITagRepository> _tagRepository = new();
    private readonly Mock<IPersonRepository> _personRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly AddPersonCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainTag _existingTag = new() { Name = "science" };

    public AddPersonCommandTests()
    {
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _tagRepository
            .Setup(x => x.GetByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainTag)null!);
        _tagRepository
            .Setup(x => x.GetByNameAsync("science", It.IsAny<CancellationToken>()))
            .ReturnsAsync(_existingTag);
        _personRepository
            .Setup(x => x.AddAsync(It.IsAny<DomainPerson>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddPersonCommandHandler(
            _readOnlyRepository.Object,
            _tagRepository.Object,
            _personRepository.Object,
            _unitOfWork.Object,
            _identityService.Object);
    }

    private AddPersonCommand CreateCommand(IEnumerable<string>? tags = null, string? userId = null) =>
        new(
            "Ada",
            "Lovelace",
            "Ada",
            "Mathematician",
            "Description",
            "British",
            "1815-12-10",
            null,
            tags ?? ["science"],
            userId ?? _user.Id.ToString());

    [Fact]
    public async Task Handle_WhenCommandIsValid_ShouldReturnPersonDTO()
    {
        var result = await _handler.Handle(
            CreateCommand(),
            TestContext.Current.CancellationToken);

        Assert.Equal("Ada", result.FirstName);
        Assert.Equal("Lovelace", result.LastName);
        Assert.Equal(new DateOnly(1815, 12, 10).ToString(), result.Birthday);
        Assert.Equal("science", Assert.Single(result.Tags).Name);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ShouldThrowInvalidOperationException()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                CreateCommand(userId: Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _personRepository.Verify(
            x => x.AddAsync(It.IsAny<DomainPerson>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenNewTagsAreProvided_ShouldCreateAndAssociateTags()
    {
        var result = await _handler.Handle(
            CreateCommand(["new-tag"]),
            TestContext.Current.CancellationToken);

        Assert.Equal("new-tag", Assert.Single(result.Tags).Name);
        _tagRepository.Verify(
            x => x.AddTag(It.Is<DomainTag>(tag => tag.Name == "new-tag")),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCommandIsValid_ShouldCommitChanges()
    {
        await _handler.Handle(CreateCommand(), TestContext.Current.CancellationToken);

        _personRepository.Verify(
            x => x.AddAsync(It.Is<DomainPerson>(person =>
                person.CreatedById == _user.Id && person.Status == Domain.Enums.PersonStatus.NotVerified),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

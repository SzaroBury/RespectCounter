using Moq;
using RespectCounter.Application.Person.Commands;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;
using DomainTag = RespectCounter.Domain.Model.Tag;

namespace RespectCounter.Application.UnitTests.Person.Commands;

public class UpdatePersonCommandTests
{
    private readonly Mock<IReadOnlyRepository> _readOnlyRepository = new();
    private readonly Mock<IPersonRepository> _personRepository = new();
    private readonly Mock<ITagRepository> _tagRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly UpdatePersonCommandHandler _handler;
    private readonly User _user = new(DateTime.UtcNow) { Username = "test-user" };
    private readonly DomainPerson _person;
    private readonly DomainTag _currentTag = new() { Name = "science" };

    public UpdatePersonCommandTests()
    {
        _person = new DomainPerson(_user, DateTime.UtcNow)
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            Profession = "Mathematician",
            Nationality = "British"
        };
        _person.Tags.Add(new PersonTag(_person, _currentTag, _user, DateTime.UtcNow));
        _readOnlyRepository
            .Setup(x => x.FindByIdAsync<User>(_user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_user);
        _personRepository
            .Setup(x => x.GetByIdAsync(_person.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_person);
        _tagRepository
            .Setup(x => x.GetByNamesWithoutTrackingAsync(
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<DomainTag>());
        _unitOfWork
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new UpdatePersonCommandHandler(
            _readOnlyRepository.Object,
            _personRepository.Object,
            _tagRepository.Object,
            _unitOfWork.Object,
            _identityService.Object);
    }

    private UpdatePersonCommand CreateCommand(
        string? personId = null,
        string? userId = null,
        IEnumerable<string>? tags = null) =>
        new(
            personId ?? _person.Id.ToString(),
            "Ada",
            "Lovelace",
            "Enchantress",
            "Mathematician",
            "Updated description",
            "British",
            "",
            "",
            tags ?? ["science"],
            userId ?? _user.Id.ToString());

    [Fact]
    public async Task Handle_WhenCommandIsValid_ShouldReturnUpdatedPersonDTO()
    {
        var result = await _handler.Handle(
            CreateCommand(),
            TestContext.Current.CancellationToken);

        Assert.Equal("Enchantress", result.NickName);
        Assert.Equal("Updated description", result.Description);
        Assert.Null(_person.Birthday);
        Assert.Null(_person.DeathDate);
    }

    [Fact]
    public async Task Handle_WhenPersonDoesNotExist_ShouldThrowInvalidOperationException()
    {
        _personRepository
            .Setup(x => x.GetByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainPerson)null!);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(
                CreateCommand(personId: Guid.Empty.ToString()),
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
                CreateCommand(userId: Guid.Empty.ToString()),
                TestContext.Current.CancellationToken));

        _personRepository.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenTagsAreUpdated_ShouldAssociateResolvedTags()
    {
        var sharedTag = new DomainTag { Name = "shared" };
        _person.Tags.Clear();
        _person.Tags.Add(new PersonTag(_person, _currentTag, _user, DateTime.UtcNow));
        _tagRepository
            .Setup(x => x.GetByNamesWithoutTrackingAsync(
                It.Is<IEnumerable<string>>(names =>
                    names.SequenceEqual(new[] { "shared", "new-tag" })),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([sharedTag]);

        var result = await _handler.Handle(
            CreateCommand(tags: ["shared", "new-tag"]),
            TestContext.Current.CancellationToken);

        Assert.Equal(
            new[] { "new-tag", "shared" },
            result.Tags.Select(tag => tag.Name).OrderBy(name => name).ToArray());
        Assert.DoesNotContain(_person.Tags, personTag => personTag.Tag.Name == "science");
        _tagRepository.Verify(
            x => x.AddTag(It.Is<DomainTag>(tag => tag.Name == "new-tag")),
            Times.Once);
    }
}

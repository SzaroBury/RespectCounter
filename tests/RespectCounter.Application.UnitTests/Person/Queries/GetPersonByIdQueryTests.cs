using Moq;
using RespectCounter.Application.Person.Queries;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;

namespace RespectCounter.Application.UnitTests.Person.Queries;

public class GetPersonByIdQueryTests
{
    private readonly Mock<IPersonRepository> _personRepository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly GetPersonByIdQueryHandler _handler;
    private readonly DomainPerson _person;

    public GetPersonByIdQueryTests()
    {
        var user = new User(DateTime.UtcNow) { Username = "test-user" };
        _person = new DomainPerson(user, DateTime.UtcNow)
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            Profession = "Mathematician"
        };
        _personRepository
            .Setup(x => x.GetByIdAsync(_person.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_person);

        _handler = new GetPersonByIdQueryHandler(_personRepository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenPersonExists_ShouldReturnMappedPersonDTO()
    {
        var result = await _handler.Handle(
            new GetPersonByIdQuery(_person.Id.ToString(), null),
            TestContext.Current.CancellationToken);

        Assert.Equal(_person.Id.ToString(), result.Id);
        Assert.Equal("Ada", result.FirstName);
        Assert.Equal("Lovelace", result.LastName);
        Assert.Equal("Mathematician", result.Profession);
    }

    [Fact]
    public async Task Handle_WhenPersonDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        _personRepository
            .Setup(x => x.GetByIdAsync(Guid.Empty, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainPerson)null!);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _handler.Handle(
                new GetPersonByIdQuery(Guid.Empty.ToString(), null),
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Handle_WhenUserIdIsEmpty_ShouldReturnPersonDTO()
    {
        var result = await _handler.Handle(
            new GetPersonByIdQuery(_person.Id.ToString(), ""),
            TestContext.Current.CancellationToken);

        Assert.Equal(_person.Id.ToString(), result.Id);
        Assert.Null(result.CurrentUsersReaction);
        _personRepository.Verify(
            x => x.GetByIdAsync(_person.Id, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

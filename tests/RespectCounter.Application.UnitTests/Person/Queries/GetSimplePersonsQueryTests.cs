using Moq;
using RespectCounter.Application.Person.Queries;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;

namespace RespectCounter.Application.UnitTests.Person.Queries;

public class GetSimplePersonsQueryTests
{
    private readonly Mock<IReadOnlyRepository> _repository = new();
    private readonly GetSimplePersonsQueryHandler _handler;

    public GetSimplePersonsQueryTests()
    {
        _handler = new GetSimplePersonsQueryHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_WhenPersonsExist_ShouldReturnMappedSimplePersonDTOs()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var persons = new List<DomainPerson>
        {
            new()
            {
                FirstName = "Ada",
                LastName = "Lovelace"
            },
            new()
            {
                FirstName = "Grace",
                LastName = "Hopper",
                NickName = "Amazing Grace"
            }
        };
        _repository
            .Setup(x => x.FindListAsync<DomainPerson>(cancellationToken))
            .ReturnsAsync(persons);

        var result = (await _handler.Handle(new GetSimplePersonsQuery(), cancellationToken)).ToArray();

        Assert.Collection(
            result,
            person =>
            {
                Assert.Equal(persons[0].Id.ToString(), person.Id);
                Assert.Equal("Ada Lovelace", person.FullName);
            },
            person =>
            {
                Assert.Equal(persons[1].Id.ToString(), person.Id);
                Assert.Equal("Grace Hopper (Amazing Grace)", person.FullName);
            });
    }

    [Fact]
    public async Task Handle_WhenNoPersonsExist_ShouldReturnEmptyCollection()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        _repository
            .Setup(x => x.FindListAsync<DomainPerson>(cancellationToken))
            .ReturnsAsync([]);

        var result = await _handler.Handle(new GetSimplePersonsQuery(), cancellationToken);

        Assert.Empty(result);
    }
}

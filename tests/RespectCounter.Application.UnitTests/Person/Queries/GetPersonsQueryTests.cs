using Moq;
using RespectCounter.Application.Person.Queries;
using RespectCounter.Application.Shared;
using RespectCounter.Application.Shared.Contracts;
using RespectCounter.Application.Shared.Enums;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using DomainPerson = RespectCounter.Domain.Model.Person;

namespace RespectCounter.Application.UnitTests.Person.Queries;

public class GetPersonsQueryTests
{
    private readonly Mock<IPersonRepository> _personRepository = new();
    private readonly Mock<IIdentityService> _identityService = new();
    private readonly GetPersonsQueryHandler _handler;

    public GetPersonsQueryTests()
    {
        _handler = new GetPersonsQueryHandler(_personRepository.Object, _identityService.Object);
    }

    [Fact]
    public async Task Handle_WhenQueryHasNoFilters_ShouldReturnPagedResult()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var user = new User(DateTime.UtcNow) { Username = "test-user" };
        var person = new DomainPerson(user, DateTime.UtcNow)
        {
            FirstName = "Ada",
            LastName = "Lovelace"
        };
        var pagedPersons = new PagedResult<DomainPerson>
        {
            Items = [person],
            TotalItems = 1,
            PageNumber = 1,
            PageSize = 10
        };
        _personRepository
            .Setup(x => x.GetPagedAsync(
                PersonSortBy.Trending,
                1,
                10,
                It.Is<IEnumerable<PersonStatus>>(statuses =>
                    statuses.SequenceEqual(new[] { PersonStatus.Verified, PersonStatus.NotVerified })),
                null,
                It.Is<IEnumerable<string>>(tags => !tags.Any()),
                null,
                cancellationToken))
            .ReturnsAsync(pagedPersons);

        var result = await _handler.Handle(
            new GetPersonsQuery(null, null, null, null, 1, 10, null),
            cancellationToken);

        Assert.Equal(1, result.TotalItems);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal("Ada", Assert.Single(result.Items).FirstName);
    }

    [Fact]
    public async Task Handle_WhenFiltersAreProvided_ShouldPassNormalizedFiltersToRepository()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var userId = Guid.NewGuid();
        var statuses = new HashSet<PersonStatus> { PersonStatus.Hidden };
        _personRepository
            .Setup(x => x.GetPagedAsync(
                PersonSortBy.LatestAdded,
                3,
                15,
                It.Is<IEnumerable<PersonStatus>>(values => values.SequenceEqual(statuses)),
                "ada lovelace",
                It.Is<IEnumerable<string>>(tags => tags.SequenceEqual(new[] { "science", "history" })),
                userId,
                cancellationToken))
            .ReturnsAsync(new PagedResult<DomainPerson>
            {
                Items = [],
                PageNumber = 3,
                PageSize = 15
            });

        await _handler.Handle(
            new GetPersonsQuery(
                "ADA LOVELACE",
                [" Science ", "History"],
                statuses,
                "LatestAdded",
                3,
                15,
                userId.ToString()),
            cancellationToken);

        _personRepository.Verify(
            x => x.GetPagedAsync(
                PersonSortBy.LatestAdded,
                3,
                15,
                It.Is<IEnumerable<PersonStatus>>(values => values.SequenceEqual(statuses)),
                "ada lovelace",
                It.Is<IEnumerable<string>>(tags => tags.SequenceEqual(new[] { "science", "history" })),
                userId,
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRepositoryReturnsNoPersons_ShouldReturnEmptyPagedResult()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        _personRepository
            .Setup(x => x.GetPagedAsync(
                It.IsAny<PersonSortBy>(),
                2,
                5,
                It.IsAny<IEnumerable<PersonStatus>>(),
                It.IsAny<string?>(),
                It.IsAny<IEnumerable<string>>(),
                It.IsAny<Guid?>(),
                cancellationToken))
            .ReturnsAsync(new PagedResult<DomainPerson>
            {
                Items = [],
                TotalItems = 0,
                PageNumber = 2,
                PageSize = 5
            });

        var result = await _handler.Handle(
            new GetPersonsQuery(null, null, null, null, 2, 5, null),
            cancellationToken);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(5, result.PageSize);
    }
}

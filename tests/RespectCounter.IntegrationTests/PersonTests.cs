using System.Net;
using System.Net.Http.Json;
using RespectCounter.Application.Shared;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;

namespace RespectCounter.IntegrationTests;

public class PersonTests : BaseIntegrationTest
{
    public PersonTests(IntegrationTestWebAppFactory factory): base(factory) { }

    [Fact]
    public async Task GetVerifiedPersons_WhenNoFilters_ShouldReturnAllVerifiedPersonsInPagedResult()
    {
        // Arrange
        IEnumerable<Person> persons = GetDummyPersons();
        await _context.Persons.AddRangeAsync(persons);

        // Act
        var response = await _client.GetAsync("/api/persons");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<PersonDTO>>();
        Assert.NotNull(result);
        Assert.Equal(3, result.TotalItems);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.All(result.Items, p => Assert.Equal("Verified", p.Status));
    }

    private static IEnumerable<Person> GetDummyPersons()
    {
        var now = DateTime.UtcNow;

        return
        [
            new() {
                Id = Guid.NewGuid(), FirstName = "Robert", LastName = "Lewandowski", NickName = "Lewy", Profession = "Footballer", Description = string.Empty,
                Birthday = new DateOnly(1988, 08, 21), DeathDate = null, Nationality = "Polish", Status = PersonStatus.Verified, AvatarUrl = null,
                Created = now, CreatedById = Guid.Empty, LastUpdated = now, LastUpdatedById = Guid.Empty
            },
            new() {
                Id = Guid.NewGuid(), FirstName = "Robert", LastName = "Kubica", NickName = string.Empty, Profession = "Racer", Description = string.Empty,
                Birthday = new DateOnly(1984, 12, 07), DeathDate = null, Nationality = "Polish", Status = PersonStatus.NotVerified, AvatarUrl = null,
                Created = now, CreatedById = Guid.Empty, LastUpdated = now, LastUpdatedById = Guid.Empty
            },
            new() {
                Id = Guid.NewGuid(), FirstName = "Andrzej", LastName = "Duda", NickName = string.Empty, Profession = "Politician", Description = string.Empty,
                Birthday = new DateOnly(1972, 05, 16), DeathDate = null, Nationality = "Polish", Status = PersonStatus.Verified, AvatarUrl = null,
                Created = now, CreatedById = Guid.Empty, LastUpdated = now, LastUpdatedById = Guid.Empty
            },
            new() {
                Id = Guid.NewGuid(), FirstName = "Donald", LastName = "Tusk", NickName = string.Empty, Profession = "Politician", Description = string.Empty,
                Birthday = new DateOnly(1957, 04, 22), DeathDate = null, Nationality = "Polish", Status = PersonStatus.Verified, AvatarUrl = null,
                Created = now, CreatedById = Guid.Empty, LastUpdated = now, LastUpdatedById = Guid.Empty
            }
        ];
    }
}
using System.Net;
using System.Net.Http.Json;
using RespectCounter.Application.Shared;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;

namespace RespectCounter.IntegrationTests;

public class ActivityTests: BaseIntegrationTest
{
    public ActivityTests(IntegrationTestWebAppFactory factory): base(factory) { }

    [Fact]
    public async Task GetVerifiedActivities_WhenNoInput_ShouldReturnAllVerifiedActivitiesInPagedResult()
    {
        // Arrange
        List<Person> persons = GetDummyPersons();
        List<Activity> activities = GetDummyActivities();
        activities[0].Person = persons[0];
        activities[1].Person = persons[1];
        await _context.Persons.AddRangeAsync(persons);
        await _context.Activities.AddRangeAsync(activities);

        // Act
        HttpResponseMessage response = await _client.GetAsync("/api/activities");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<ActivityDTO>>();
        Assert.NotNull(result);
        Assert.NotEmpty(result.Items);
        Assert.Equal(1, result.TotalItems);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.All(result.Items, p => Assert.Equal("Verified", p.Status));
    }

    private static List<Activity> GetDummyActivities()
    {
        var now = DateTime.UtcNow;

        return
        [
            new()
            {
                Id = Guid.NewGuid(),
                Value = "Milik jest słaby",
                Description = "Test description",
                Source = "Dude, just trust me",
                Location = string.Empty,
                OccurredAt = null,
                Status = ActivityStatus.NotVerified,
                Type = ActivityType.Quote,
                PersonId = Guid.Empty,

                Created = now,
                CreatedById = Guid.Empty,
                LastUpdated = now,
                LastUpdatedById = Guid.Empty
            },
            new()
            {
                Id = Guid.NewGuid(),
                Value = "Monaco GP 2010: Robeeeeeeeert Kubica P2 in Quali",
                Description = "Można utknąć w eeeee korku",
                Source = "https://www.youtube.com/watch?v=qbYMoKxif6I",
                Location = "Monaco, MC",
                OccurredAt = new DateTime(2010, 05, 15),
                Status = ActivityStatus.Verified,
                Type = ActivityType.Action,
                PersonId = Guid.Empty,

                Created = now,
                CreatedById = Guid.Empty,
                LastUpdated = now,
                LastUpdatedById = Guid.Empty
            },            
        ];

        //CreateDummyActivity(RLactivity, RL, "Milik jest słaby", "", "Test description", "Dude, just trust me", type: ActivityType.Quote),
        //CreateDummyActivity(RKactivity, RK, "Monaco GP 2010: Robeeeeeeeert Kubica P2 in Quali", "Monaco, MC", "Można utknąć w eeeee korku", "https://www.youtube.com/watch?v=qbYMoKxif6I", type:ActivityType.Act, happend: new DateTime(2010, 05, 15), status: ActivityStatus.Verified)
    }

    private static List<Person> GetDummyPersons()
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
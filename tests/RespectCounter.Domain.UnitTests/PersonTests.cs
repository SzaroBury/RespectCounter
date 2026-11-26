using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;

namespace RespectCounter.Domain.UnitTests;

public class PersonTests
{
    [Fact]
    public void Verify_SetsVerifiedStatusAndAuditFields()
    {
        var (person, user, updatedAt) = CreatePerson();

        person.Verify(user, updatedAt);

        Assert.Equal(PersonStatus.Verified, person.Status);
        Assert.Equal(updatedAt, person.LastUpdated);
        Assert.Equal(user.Id, person.LastUpdatedById);
        Assert.Same(user, person.LastUpdatedBy);
    }

    [Fact]
    public void Hide_SetsHiddenStatusAndAuditFields()
    {
        var (person, user, updatedAt) = CreatePerson();

        person.Hide(user, updatedAt);

        Assert.Equal(PersonStatus.Hidden, person.Status);
        Assert.Equal(updatedAt, person.LastUpdated);
        Assert.Equal(user.Id, person.LastUpdatedById);
        Assert.Same(user, person.LastUpdatedBy);
    }

    private static (Person Person, User User, DateTime UpdatedAt) CreatePerson()
    {
        var now = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var user = new User(now);
        return (new Person(user, now), user, now.AddDays(1));
    }
}
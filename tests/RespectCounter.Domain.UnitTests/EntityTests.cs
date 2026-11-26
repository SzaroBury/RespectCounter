using RespectCounter.Domain.Model;

namespace RespectCounter.Domain.UnitTests;

public class EntityTests
{
    [Fact]
    public void SoftDelete_SetsDeletedAndUpdatesAuditFields()
    {
        var now = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var user = new User(now);
        var person = new Person(user, now);
        var deletedAt = now.AddDays(1);

        person.SoftDelete(user, deletedAt);

        Assert.True(person.Deleted);
        Assert.Equal(deletedAt, person.LastUpdated);
        Assert.Equal(user.Id, person.LastUpdatedById);
        Assert.Same(user, person.LastUpdatedBy);
    }
}
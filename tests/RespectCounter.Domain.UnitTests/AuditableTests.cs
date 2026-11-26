using RespectCounter.Domain.Model;

namespace RespectCounter.Domain.UnitTests;

public class AuditableTests
{
    [Fact]
    public void EntityConstructor_InitializesCreationAndUpdateAuditFields()
    {
        var now = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var user = new User(now);

        var person = new Person(user, now);

        Assert.Equal(now, person.Created);
        Assert.Equal(now, person.LastUpdated);
        Assert.Equal(user.Id, person.CreatedById);
        Assert.Equal(user.Id, person.LastUpdatedById);
        Assert.Same(user, person.CreatedBy);
        Assert.Same(user, person.LastUpdatedBy);
    }
}
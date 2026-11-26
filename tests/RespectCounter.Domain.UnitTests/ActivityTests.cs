using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;

namespace RespectCounter.Domain.UnitTests;

public class ActivityTests
{
    [Fact]
    public void Verify_SetsVerifiedStatusAndAuditFields()
    {
        var (activity, user, updatedAt) = CreateActivity();

        activity.Verify(user, updatedAt);

        Assert.Equal(ActivityStatus.Verified, activity.Status);
        Assert.Equal(updatedAt, activity.LastUpdated);
        Assert.Equal(user.Id, activity.LastUpdatedById);
        Assert.Same(user, activity.LastUpdatedBy);
    }

    [Fact]
    public void Hide_SetsHiddenStatusAndAuditFields()
    {
        var (activity, user, updatedAt) = CreateActivity();

        activity.Hide(user, updatedAt);

        Assert.Equal(ActivityStatus.Hidden, activity.Status);
        Assert.Equal(updatedAt, activity.LastUpdated);
        Assert.Equal(user.Id, activity.LastUpdatedById);
        Assert.Same(user, activity.LastUpdatedBy);
    }

    private static (Activity Activity, User User, DateTime UpdatedAt) CreateActivity()
    {
        var now = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var user = new User(now);
        return (new Activity(user, now), user, now.AddDays(1));
    }
}
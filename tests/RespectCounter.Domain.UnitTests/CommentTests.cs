using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;

namespace RespectCounter.Domain.UnitTests;

public class CommentTests
{
    [Fact]
    public void Edit_ChangesContentAndAuditFields()
    {
        var (comment, user, updatedAt) = CreateComment();

        comment.Edit("Updated content", user, updatedAt);

        Assert.Equal("Updated content", comment.Content);
        Assert.Equal(updatedAt, comment.LastUpdated);
        Assert.Equal(user.Id, comment.LastUpdatedById);
        Assert.Same(user, comment.LastUpdatedBy);
    }

    [Fact]
    public void Hide_SetsHiddenStatusAndAuditFields()
    {
        var (comment, user, updatedAt) = CreateComment();

        comment.Hide(user, updatedAt);

        Assert.Equal(CommentStatus.Hidden, comment.Status);
        Assert.Equal(updatedAt, comment.LastUpdated);
        Assert.Equal(user.Id, comment.LastUpdatedById);
        Assert.Same(user, comment.LastUpdatedBy);
    }

    [Fact]
    public void ChildrenCount_IncludesAllDescendants()
    {
        var root = new Comment();
        var child = new Comment();
        child.Children.Add(new Comment());
        root.Children.Add(child);

        Assert.Equal(2, root.ChildrenCount);
    }

    private static (Comment Comment, User User, DateTime UpdatedAt) CreateComment()
    {
        var now = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var user = new User(now);
        return (new Comment(user, now), user, now.AddDays(1));
    }
}
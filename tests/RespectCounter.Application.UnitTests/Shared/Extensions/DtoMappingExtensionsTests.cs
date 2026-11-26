using System.Security.Claims;
using RespectCounter.Application.Shared.DTOs;
using RespectCounter.Application.Shared.Extensions;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using DomainActivity = RespectCounter.Domain.Model.Activity;
using DomainComment = RespectCounter.Domain.Model.Comment;
using DomainPerson = RespectCounter.Domain.Model.Person;
using DomainTag = RespectCounter.Domain.Model.Tag;

namespace RespectCounter.Application.UnitTests.Shared.Extensions;

public class DtoMappingExtensionsTests
{
    [Fact]
    public void ToActivityDTO_ShouldMapActivityFieldsAndUseDefaultAvatarWhenPersonIsMissing()
    {
        var user = new User(DateTime.UtcNow) { Username = "author" };
        var activity = new DomainActivity(user, DateTime.UtcNow)
        {
            Value = "Won a prize",
            Description = "An achievement",
            Location = "London",
            Source = "News",
            OccurredAt = new DateTime(2025, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            Person = null!,
            Comments = [],
            Tags = [],
            Reactions = []
        };
        var tag = new DomainTag(user, DateTime.UtcNow) { Name = "science" };
        activity.Tags.Add(new ActivityTag(activity, tag, user, DateTime.UtcNow));
        activity.Reactions.Add(new ActivityReaction(activity, ReactionType.Like, user, DateTime.UtcNow));

        var result = activity.ToDTO(user.Id);

        Assert.Equal(activity.Id.ToString(), result.Id);
        Assert.Equal("??", result.PersonId);
        Assert.Equal("? ?", result.PersonFullName);
        Assert.Equal("default.jpg", result.PersonImagePath);
        Assert.Equal("NotVerified", result.Status);
        Assert.Equal("author", result.CreatedBy);
        Assert.Equal("Won a prize", result.Value);
        Assert.Equal("An achievement", result.Description);
        Assert.Equal("London", result.Location);
        Assert.Equal("News", result.Source);
        Assert.Equal("science", result.Tags);
        Assert.Equal(activity.OccurredAt.Value.ToString("o"), result.OccurredAt);
        Assert.Equal(0, result.CommentsCount);
        Assert.Equal((int)activity.Type, result.Type);
        Assert.Equal((int)ReactionType.Like, result.Respect);
        Assert.Equal(ReactionType.Like, result.CurrentUsersReaction);
    }

    [Fact]
    public void ToPersonDTO_ShouldMapPersonFieldsAndDefaultAvatar()
    {
        var user = new User(DateTime.UtcNow) { Username = "author" };
        var person = new DomainPerson(user, DateTime.UtcNow)
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            NickName = "Enchantress",
            Profession = "Mathematician",
            Description = "Pioneer",
            Nationality = "British",
            AvatarUrl = null,
            Birthday = new DateOnly(1815, 12, 10),
            DeathDate = new DateOnly(1852, 11, 27)
        };
        var tag = new DomainTag(user, DateTime.UtcNow) { Name = "science" };
        person.Tags.Add(new PersonTag(person, tag, user, DateTime.UtcNow));
        person.Activities.Add(new DomainActivity(user, DateTime.UtcNow));
        person.Reactions.Add(new PersonReaction(person, ReactionType.Love, user, DateTime.UtcNow));

        var result = person.ToDTO(user.Id);

        Assert.Equal(person.Id.ToString(), result.Id);
        Assert.Equal("Ada", result.FirstName);
        Assert.Equal("Lovelace", result.LastName);
        Assert.Equal("Enchantress", result.NickName);
        Assert.Equal("Ada Lovelace (Enchantress)", result.FullName);
        Assert.Equal("Mathematician", result.Profession);
        Assert.Equal("Pioneer", result.Description);
        Assert.Equal("default.jpg", result.AvatarUrl);
        Assert.Equal("British", result.Nationality);
        Assert.Equal(person.Birthday.Value.ToString(), result.Birthday);
        Assert.Equal(person.DeathDate.Value.ToString(), result.DeathDate);
        Assert.Equal("author", result.CreatedBy);
        Assert.Single(result.Tags);
        Assert.Equal(1, result.ActivitiesCount);
        Assert.Equal(0, result.CommentsCount);
        Assert.Equal((int)ReactionType.Love, result.Respect);
        Assert.Equal(ReactionType.Love, result.CurrentUsersReaction);
    }

    [Fact]
    public void ToCommentDTO_ShouldMapFieldsAndRespectRequestedChildDepth()
    {
        var user = new User(DateTime.UtcNow) { Username = "commenter" };
        var now = DateTime.UtcNow;
        var root = new DomainComment(user, now) { Content = "Root comment" };
        var child = new DomainComment(user, now) { Content = "Child comment" };
        var grandchild = new DomainComment(user, now) { Content = "Grandchild comment" };
        child.Children = [grandchild];
        root.Children = [child];
        root.Reactions.Add(new CommentReaction(root, ReactionType.Like, user, now));

        var result = root.ToDTO(levelsToSearch: 1, user.Id);

        Assert.Equal(root.Id.ToString(), result.Id);
        Assert.Equal("commenter", result.CreatedBy);
        Assert.Equal("default.jpg", result.AvatarUrl);
        Assert.Equal("Root comment", result.Content);
        Assert.Equal(1, result.Respect);
        Assert.Equal(2, result.ChildrenCount);
        var mappedChild = Assert.Single(result.Children);
        Assert.Equal("Child comment", mappedChild.Content);
        Assert.Empty(mappedChild.Children);
        Assert.Equal(ReactionType.Like, result.CurrentUsersReaction);

        Assert.Empty(root.ToDTO(levelsToSearch: 0).Children);
    }

    [Fact]
    public void ToTagDTO_ShouldMapTagFieldsAndCounts()
    {
        var user = new User(DateTime.UtcNow);
        var tag = new DomainTag(user, DateTime.UtcNow)
        {
            Name = "science",
            Description = "Scientific topics"
        };
        var person = new DomainPerson(user, DateTime.UtcNow);
        var activity = new DomainActivity(user, DateTime.UtcNow);
        tag.Persons.Add(new PersonTag(person, tag, user, DateTime.UtcNow));
        tag.Activities.Add(new ActivityTag(activity, tag, user, DateTime.UtcNow));

        var result = tag.ToDTO();

        Assert.Equal("science", result.Name);
        Assert.Equal("Scientific topics", result.Description);
        Assert.Equal(1, result.CountActivities);
        Assert.Equal(1, result.CountPersons);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void ToClaimDTO_ShouldMapClaimTypeAndValue()
    {
        var claim = new Claim(ClaimTypes.Name, "Ada");

        var result = claim.ToDTO();

        Assert.Equal(ClaimTypes.Name, result.Type);
        Assert.Equal("Ada", result.Value);
    }

    [Fact]
    public void ToSimplePersonDTO_ShouldIncludeNicknameWhenPresent()
    {
        var person = new DomainPerson
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            NickName = "Enchantress"
        };

        var result = person.ToSimpleDTO();

        Assert.Equal(person.Id.ToString(), result.Id);
        Assert.Equal("Ada Lovelace (Enchantress)", result.FullName);
    }

    [Fact]
    public void ToSimplePersonDTO_ShouldOmitEmptyNickname()
    {
        var person = new DomainPerson
        {
            FirstName = "Ada",
            LastName = "Lovelace",
            NickName = ""
        };

        var result = person.ToSimpleDTO();

        Assert.Equal("Ada Lovelace", result.FullName);
        Assert.DoesNotContain("()", result.FullName);
    }

    [Fact]
    public void ToSimpleTagDTO_ShouldMapTagIdAndName()
    {
        var tag = new DomainTag { Name = "science" };

        var result = tag.ToSimpleDTO();

        Assert.Equal(tag.Id.ToString(), result.Id);
        Assert.Equal("science", result.Name);
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RespectCounter.Domain.Enums;
using RespectCounter.Domain.Model;
using RespectCounter.Infrastructure.Identity;

namespace RespectCounter.Infrastructure.Seed;

public class DemoDataSeeder(
    RespectDbContext context,
    UserManager<CustomIdentityUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager)
{
    private const string AdminPassword = "Admin123!";
    private const string RegularUserPassword = "User123!";

    private readonly RespectDbContext _context = context;
    private readonly UserManager<CustomIdentityUser> _userManager = userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager = roleManager;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        await SeedIdentityAsync(now, cancellationToken);
        await SeedPersonsAsync(now, cancellationToken);
        await SeedActivitiesAsync(now, cancellationToken);
        await SeedCommentsAsync(now, cancellationToken);
        await SeedTagsAsync(now, cancellationToken);
        await SeedPersonTagsAsync(now, cancellationToken);
        await SeedActivityTagsAsync(now, cancellationToken);
        await SeedReactionsAsync(now, cancellationToken);
    }

    private async Task SeedIdentityAsync(DateTime now, CancellationToken cancellationToken)
    {
        await EnsureRoleAsync("Admin", DemoIds.AdminRoleId);
        await EnsureRoleAsync("User", DemoIds.UserRoleId);

        var systemUser = await EnsureIdentityUserAsync(
            DemoIds.SystemUserId,
            "system_user",
            email: null,
            password: null);
        await EnsureUserProfileAsync(systemUser.Id, "System", now, cancellationToken);

        var admin = await EnsureIdentityUserAsync(
            DemoIds.AdminUserId,
            "admin",
            "admin@example.com",
            AdminPassword);
        await EnsureUserProfileAsync(admin.Id, "admin", now, cancellationToken);
        await EnsureUserRoleAsync(admin, "Admin");

        var regularUser = await EnsureIdentityUserAsync(
            DemoIds.RegularUserId,
            "user",
            "user@example.com",
            RegularUserPassword);
        await EnsureUserProfileAsync(regularUser.Id, "user", now, cancellationToken);
        await EnsureUserRoleAsync(regularUser, "User");
    }

    private async Task EnsureRoleAsync(string roleName, Guid roleId)
    {
        if (await _roleManager.RoleExistsAsync(roleName))
        {
            return;
        }

        var result = await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName)
        {
            Id = roleId
        });

        EnsureIdentityOperationSucceeded(result, $"create the '{roleName}' role");
    }

    private async Task<CustomIdentityUser> EnsureIdentityUserAsync(
        Guid userId,
        string username,
        string? email,
        string? password)
    {
        var identityUser = await _userManager.FindByIdAsync(userId.ToString())
            ?? await _userManager.FindByNameAsync(username);

        if (identityUser is not null)
        {
            return identityUser;
        }

        identityUser = new CustomIdentityUser
        {
            Id = userId,
            UserName = username,
            Email = email,
            EmailConfirmed = email is not null
        };

        var result = password is null
            ? await _userManager.CreateAsync(identityUser)
            : await _userManager.CreateAsync(identityUser, password);

        EnsureIdentityOperationSucceeded(result, $"create the '{username}' account");
        return identityUser;
    }

    private async Task EnsureUserProfileAsync(
        Guid identityUserId,
        string username,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var profile = new User(now)
        {
            Id = identityUserId,
            Username = username,
            CreatedById = DemoIds.SystemUserId,
            LastUpdatedById = DemoIds.SystemUserId
        };

        await AddMissingEntitiesAsync(
            _context.DomainUsers,
            [profile],
            cancellationToken);
    }

    private async Task EnsureUserRoleAsync(CustomIdentityUser user, string roleName)
    {
        if (await _userManager.IsInRoleAsync(user, roleName))
        {
            return;
        }

        var result = await _userManager.AddToRoleAsync(user, roleName);
        EnsureIdentityOperationSucceeded(result, $"assign the '{roleName}' role");
    }

    private Task SeedPersonsAsync(DateTime now, CancellationToken cancellationToken)
    {
        return AddMissingEntitiesAsync(_context.Persons,
        [
            CreatePerson(
                DemoIds.LewandowskiPersonId,
                "Robert",
                "Lewandowski",
                "Footballer",
                new DateOnly(1988, 8, 21),
                "Polish",
                now,
                nickname: "Lewy"),
            CreatePerson(
                DemoIds.KubicaPersonId,
                "Robert",
                "Kubica",
                "Racer",
                new DateOnly(1984, 12, 7),
                "Polish",
                now,
                status: PersonStatus.NotVerified),
            CreatePerson(
                DemoIds.DudaPersonId,
                "Andrzej",
                "Duda",
                "Politician",
                new DateOnly(1972, 5, 16),
                "Polish",
                now),
            CreatePerson(
                DemoIds.TuskPersonId,
                "Donald",
                "Tusk",
                "Politician",
                new DateOnly(1957, 4, 22),
                "Polish",
                now)
        ], cancellationToken);
    }

    private Task SeedActivitiesAsync(DateTime now, CancellationToken cancellationToken)
    {
        return AddMissingEntitiesAsync(_context.Activities,
        [
            CreateActivity(
                DemoIds.LewandowskiQuoteActivityId,
                DemoIds.LewandowskiPersonId,
                "Milik jest słaby",
                "",
                "Test description",
                "Dude, just trust me",
                now,
                type: ActivityType.Quote),
            CreateActivity(
                DemoIds.KubicaActionActivityId,
                DemoIds.KubicaPersonId,
                "Monaco GP 2010: Robeeeeeeeert Kubica P2 in Quali",
                "Monaco, MC",
                "Można utknąć w eeeee korku",
                "https://www.youtube.com/watch?v=qbYMoKxif6I",
                now,
                occurredAt: new DateTime(2010, 5, 15),
                type: ActivityType.Action,
                status: ActivityStatus.Verified)
        ], cancellationToken);
    }

    private Task SeedCommentsAsync(DateTime now, CancellationToken cancellationToken)
    {
        return AddMissingEntitiesAsync(_context.Comment,
        [
            CreateComment(
                DemoIds.LewandowskiCommentId,
                "Najlepszy zawodnik!",
                now,
                directChildrenCount: 2,
                allChildrenCount: 2,
                personId: DemoIds.LewandowskiPersonId),
            CreateComment(
                DemoIds.LewandowskiCommentReplyOneId,
                "No nie wiem. Milik lepszy!",
                now,
                parentId: DemoIds.LewandowskiCommentId),
            CreateComment(
                DemoIds.LewandowskiCommentReplyTwoId,
                "Jest całkiem dobry faktycznie",
                now,
                parentId: DemoIds.LewandowskiCommentId),
            CreateComment(
                DemoIds.LewandowskiActivityCommentId,
                "Fajność!",
                now,
                directChildrenCount: 2,
                allChildrenCount: 2,
                activityId: DemoIds.LewandowskiQuoteActivityId),
            CreateComment(
                DemoIds.LewandowskiActivityCommentReplyOneId,
                "Zgadza się!",
                now,
                parentId: DemoIds.LewandowskiActivityCommentId),
            CreateComment(
                DemoIds.LewandowskiActivityCommentReplyTwoId,
                "Też się zgadzam. Fajność!",
                now,
                parentId: DemoIds.LewandowskiActivityCommentId),
            CreateComment(
                DemoIds.LewandowskiNegativeCommentId,
                "Niefajność",
                now,
                directChildrenCount: 1,
                allChildrenCount: 1,
                activityId: DemoIds.LewandowskiQuoteActivityId),
            CreateComment(
                DemoIds.LewandowskiNegativeCommentReplyId,
                "Nie zgadzam się. Fajność.",
                now,
                parentId: DemoIds.LewandowskiNegativeCommentId),
            CreateComment(
                DemoIds.KubicaActivityCommentId,
                "Lepsza weeeeeersja: https://www.youtube.com/watch?v=vmLonweq6wA",
                now,
                activityId: DemoIds.KubicaActionActivityId),
            CreateComment(
                DemoIds.DudaCommentId,
                "Bardzo memiczna osoba",
                now,
                directChildrenCount: 2,
                allChildrenCount: 3,
                personId: DemoIds.DudaPersonId),
            CreateComment(
                DemoIds.DudaCommentReplyId,
                "Hańba!",
                now,
                parentId: DemoIds.DudaCommentId),
            CreateComment(
                DemoIds.DudaCommentResponseId,
                "Chyba ty",
                now,
                parentId: DemoIds.DudaCommentId),
            CreateComment(
                DemoIds.DudaCommentResponseReplyId,
                "Nie, bo ty",
                now,
                parentId: DemoIds.DudaCommentResponseId),
            CreateComment(
                DemoIds.DudaSecondCommentId,
                "Ja tam mu nei ufam",
                now,
                personId: DemoIds.DudaPersonId),
            CreateComment(
                DemoIds.DudaThirdCommentId,
                "Nie lubiem go, bo Andrzej to dziwne imię",
                now,
                personId: DemoIds.DudaPersonId)
        ], cancellationToken);
    }

    private Task SeedTagsAsync(DateTime now, CancellationToken cancellationToken)
    {
        return AddMissingEntitiesAsync(_context.Tags,
        [
            CreateTag(DemoIds.SportTagId, "Sport", now),
            CreateTag(DemoIds.FootballTagId, "Football", now),
            CreateTag(DemoIds.FcBarcelonaTagId, "FC Barcelona", now),
            CreateTag(DemoIds.F1TagId, "F1", now),
            CreateTag(DemoIds.WecTagId, "WEC", now),
            CreateTag(DemoIds.PoliticsTagId, "Politics", now),
            CreateTag(DemoIds.PisTagId, "PiS", now),
            CreateTag(DemoIds.PoTagId, "PO", now)
        ], cancellationToken);
    }

    private async Task SeedPersonTagsAsync(DateTime now, CancellationToken cancellationToken)
    {
        var links = new[]
        {
            (DemoIds.LewandowskiPersonId, DemoIds.SportTagId),
            (DemoIds.KubicaPersonId, DemoIds.SportTagId),
            (DemoIds.LewandowskiPersonId, DemoIds.FootballTagId),
            (DemoIds.LewandowskiPersonId, DemoIds.FcBarcelonaTagId),
            (DemoIds.KubicaPersonId, DemoIds.F1TagId),
            (DemoIds.KubicaPersonId, DemoIds.WecTagId),
            (DemoIds.KubicaPersonId, DemoIds.PoliticsTagId),
            (DemoIds.TuskPersonId, DemoIds.PoliticsTagId),
            (DemoIds.DudaPersonId, DemoIds.PisTagId),
            (DemoIds.TuskPersonId, DemoIds.PoTagId)
        };

        foreach (var (personId, tagId) in links)
        {
            var exists = await _context.PersonTag.AnyAsync(
                link => link.PersonId == personId && link.TagId == tagId,
                cancellationToken);

            if (!exists)
            {
                _context.PersonTag.Add(new PersonTag(
                    personId,
                    tagId,
                    DemoIds.SystemUserId,
                    now));
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedActivityTagsAsync(DateTime now, CancellationToken cancellationToken)
    {
        var links = new[]
        {
            (DemoIds.LewandowskiQuoteActivityId, DemoIds.SportTagId),
            (DemoIds.LewandowskiQuoteActivityId, DemoIds.FootballTagId),
            (DemoIds.KubicaActionActivityId, DemoIds.SportTagId),
            (DemoIds.KubicaActionActivityId, DemoIds.F1TagId)
        };

        foreach (var (activityId, tagId) in links)
        {
            var exists = await _context.ActivityTags.AnyAsync(
                link => link.ActivityId == activityId && link.TagId == tagId,
                cancellationToken);

            if (!exists)
            {
                _context.ActivityTags.Add(new ActivityTag(
                    activityId,
                    tagId,
                    DemoIds.SystemUserId,
                    now));
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedReactionsAsync(DateTime now, CancellationToken cancellationToken)
    {
        await AddMissingEntitiesAsync(_context.PersonReactions,
        [
            CreatePersonReaction(DemoIds.LewandowskiHateReactionId, ReactionType.Hate, DemoIds.LewandowskiPersonId, now),
            CreatePersonReaction(DemoIds.LewandowskiLikeReactionId, ReactionType.Like, DemoIds.LewandowskiPersonId, now),
            CreatePersonReaction(DemoIds.LewandowskiDislikeReactionId, ReactionType.Dislike, DemoIds.LewandowskiPersonId, now),
            CreatePersonReaction(DemoIds.LewandowskiSecondLikeReactionId, ReactionType.Like, DemoIds.LewandowskiPersonId, now),
            CreatePersonReaction(DemoIds.LewandowskiLoveReactionOneId, ReactionType.Love, DemoIds.LewandowskiPersonId, now),
            CreatePersonReaction(DemoIds.LewandowskiLoveReactionTwoId, ReactionType.Love, DemoIds.LewandowskiPersonId, now),
            CreatePersonReaction(DemoIds.LewandowskiLoveReactionThreeId, ReactionType.Love, DemoIds.LewandowskiPersonId, now),
            CreatePersonReaction(DemoIds.LewandowskiLoveReactionFourId, ReactionType.Love, DemoIds.LewandowskiPersonId, now)
        ], cancellationToken);

        await AddMissingEntitiesAsync(_context.ActivityReactions,
        [
            CreateActivityReaction(DemoIds.LewandowskiActivityLikeReactionId, ReactionType.Like, DemoIds.LewandowskiQuoteActivityId, now),
            CreateActivityReaction(DemoIds.LewandowskiActivityDislikeReactionId, ReactionType.Dislike, DemoIds.LewandowskiQuoteActivityId, now),
            CreateActivityReaction(DemoIds.LewandowskiActivitySecondLikeReactionId, ReactionType.Like, DemoIds.LewandowskiQuoteActivityId, now),
            CreateActivityReaction(DemoIds.LewandowskiActivityLoveReactionId, ReactionType.Love, DemoIds.LewandowskiQuoteActivityId, now)
        ], cancellationToken);

        await AddMissingEntitiesAsync(_context.CommentReactions,
        [
            CreateCommentReaction(DemoIds.LewandowskiCommentLoveReactionId, ReactionType.Love, DemoIds.LewandowskiCommentId, now),
            CreateCommentReaction(DemoIds.LewandowskiActivityCommentLikeReactionId, ReactionType.Like, DemoIds.LewandowskiActivityCommentId, now),
            CreateCommentReaction(DemoIds.LewandowskiActivityCommentLoveReactionId, ReactionType.Love, DemoIds.LewandowskiActivityCommentId, now)
        ], cancellationToken);
    }

    private async Task AddMissingEntitiesAsync<TEntity>(
        DbSet<TEntity> dbSet,
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken)
        where TEntity : Entity
    {
        var entitiesToSeed = entities.ToArray();
        var ids = entitiesToSeed.Select(entity => entity.Id).ToArray();
        var existingIds = await dbSet
            .Where(entity => ids.Contains(entity.Id))
            .Select(entity => entity.Id)
            .ToListAsync(cancellationToken);
        var existingIdSet = existingIds.ToHashSet();

        dbSet.AddRange(entitiesToSeed.Where(entity => !existingIdSet.Contains(entity.Id)));
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static Person CreatePerson(
        Guid id,
        string firstName,
        string lastName,
        string profession,
        DateOnly birthDate,
        string nationality,
        DateTime now,
        string nickname = "",
        DateOnly? deathDate = null,
        PersonStatus status = PersonStatus.Verified,
        string description = "Test desc")
    {
        return new Person
        {
            Id = id,
            FirstName = firstName,
            LastName = lastName,
            NickName = nickname,
            Profession = profession,
            Description = description,
            Birthday = birthDate,
            DeathDate = deathDate,
            Nationality = nationality,
            Status = status,
            AvatarUrl = null,
            Created = now,
            CreatedById = DemoIds.SystemUserId,
            LastUpdated = now,
            LastUpdatedById = DemoIds.SystemUserId
        };
    }

    private static Activity CreateActivity(
        Guid id,
        Guid personId,
        string value,
        string location,
        string description,
        string source,
        DateTime now,
        DateTime? occurredAt = null,
        ActivityType type = ActivityType.Quote,
        ActivityStatus status = ActivityStatus.NotVerified)
    {
        return new Activity
        {
            Id = id,
            Value = value,
            Location = location,
            Description = description,
            Source = source,
            OccurredAt = occurredAt,
            Type = type,
            Status = status,
            PersonId = personId,
            Created = now,
            CreatedById = DemoIds.SystemUserId,
            LastUpdated = now,
            LastUpdatedById = DemoIds.SystemUserId
        };
    }

    private static Comment CreateComment(
        Guid id,
        string content,
        DateTime now,
        int directChildrenCount = 0,
        int allChildrenCount = 0,
        Guid? personId = null,
        Guid? activityId = null,
        Guid? parentId = null)
    {
        return new Comment
        {
            Id = id,
            Content = content,
            DirectChildrenCount = directChildrenCount,
            AllChildrenCount = allChildrenCount,
            PersonId = personId,
            ActivityId = activityId,
            ParentId = parentId,
            Created = now,
            CreatedById = DemoIds.SystemUserId,
            LastUpdated = now,
            LastUpdatedById = DemoIds.SystemUserId
        };
    }

    private static Tag CreateTag(Guid id, string name, DateTime now, string description = "Test desc")
    {
        return new Tag
        {
            Id = id,
            Name = name,
            Description = description,
            Created = now,
            CreatedById = DemoIds.SystemUserId,
            LastUpdated = now,
            LastUpdatedById = DemoIds.SystemUserId
        };
    }

    private static PersonReaction CreatePersonReaction(
        Guid id,
        ReactionType type,
        Guid personId,
        DateTime now)
    {
        return new PersonReaction
        {
            Id = id,
            ReactionType = type,
            PersonId = personId,
            Created = now,
            CreatedById = DemoIds.SystemUserId,
            LastUpdated = now,
            LastUpdatedById = DemoIds.SystemUserId
        };
    }

    private static ActivityReaction CreateActivityReaction(
        Guid id,
        ReactionType type,
        Guid activityId,
        DateTime now)
    {
        return new ActivityReaction
        {
            Id = id,
            ReactionType = type,
            ActivityId = activityId,
            Created = now,
            CreatedById = DemoIds.SystemUserId,
            LastUpdated = now,
            LastUpdatedById = DemoIds.SystemUserId
        };
    }

    private static CommentReaction CreateCommentReaction(
        Guid id,
        ReactionType type,
        Guid commentId,
        DateTime now)
    {
        return new CommentReaction
        {
            Id = id,
            ReactionType = type,
            CommentId = commentId,
            Created = now,
            CreatedById = DemoIds.SystemUserId,
            LastUpdated = now,
            LastUpdatedById = DemoIds.SystemUserId
        };
    }

    private static void EnsureIdentityOperationSucceeded(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not {operation}: {errors}");
        }
    }
}

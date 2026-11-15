using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RespectCounter.Application.Shared.Contracts;

namespace RespectCounter.Infrastructure.Seed;

public class DemoImageSeeder
{
    private readonly ILogger<DemoImageSeeder> _logger;
    private readonly RespectDbContext _context;
    private readonly IImageService _imageService;
    private const string _defaultSeedAssetsPath = "../SeedData/images";
    private static readonly Dictionary<Guid, string> ImagesByPersonId = new()
    {
        [DemoIds.LewandowskiPersonId] = "person_lewandowski.jpg",
        [DemoIds.KubicaPersonId] = "person_kubica.jpg"
    };

    public DemoImageSeeder(
        ILogger<DemoImageSeeder> logger, 
        RespectDbContext context, 
        IImageService imageService)
    {
        _logger = logger;
        _context = context;
        _imageService = imageService;
    }

    public async Task SeedPersonImagesAsync(string seedAssetsPath = _defaultSeedAssetsPath, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting persons image seeding...");
        var ids = ImagesByPersonId.Keys.ToArray();
        var personsById = await _context.Persons
            .Where(person => ids.Contains(person.Id))
            .ToDictionaryAsync(person => person.Id, cancellationToken);
        
        foreach (var (personId, fileName) in ImagesByPersonId)
        {
            if (!personsById.TryGetValue(personId, out var person))
            {
                _logger.LogWarning("Demo person {PersonId} was not found; skipping its image.", personId);
                continue;
            }

            if (!string.IsNullOrWhiteSpace(person.AvatarUrl))
            {
                continue;
            }

            var sourcePath = Path.Combine(seedAssetsPath, "persons", fileName);
            var avatarUrl = await SeedSingleImage(person.Id, sourcePath, "persons");

            if (avatarUrl is not null)
            {
                person.AvatarUrl = avatarUrl;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Persons image seeding completed.");
    }

    private async Task<string?> SeedSingleImage(Guid personId, string sourcePath, string targetFolder)
    {
        if (!File.Exists(sourcePath))
        {
            _logger.LogWarning("Seed asset not found at {SourcePath}; skipping image for person {PersonId}.", sourcePath, personId);
            return null;
        }

        var uniqueFileName = "person_" + personId.ToString() + Path.GetExtension(sourcePath);

        using var stream = File.OpenRead(sourcePath);
        var contentType = sourcePath.EndsWith(".jpg") ? "image/jpeg" : "image/png";

        return await _imageService.SaveImageAsync(
            stream,
            uniqueFileName,
            contentType,
            targetFolder
        );
    }
}
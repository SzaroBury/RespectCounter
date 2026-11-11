using Microsoft.Extensions.Logging;
using RespectCounter.Application.Shared.Contracts;

namespace RespectCounter.Infrastructure.Services;

public class LocalImageService : IImageService
{
    private readonly ILogger<LocalImageService> _logger;
    private readonly string _basePath;

    public LocalImageService(string basePath, ILogger<LocalImageService> logger)
    {
        _logger = logger;
        _basePath = Path.Combine(basePath, "images"); 
        Directory.CreateDirectory(_basePath); 
    }

    public Task DeleteImageAsync(string fileIdentifier)
    {
        var fullPath = Path.Combine(_basePath, fileIdentifier);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    public async Task<string> SaveImageAsync(Stream fileStream, string fileName, string contentType, string folderName)
    {
        var targetFolder = Path.Combine(_basePath, folderName);
        Directory.CreateDirectory(targetFolder);

        var fullPath = Path.Combine(targetFolder, fileName);
        _logger.LogInformation("Saving image to {Path}", fullPath);

        using (var file = new FileStream(fullPath, FileMode.Create))
        {
            await fileStream.CopyToAsync(file);
        }

        return $"/images/{folderName}/{fileName}"; 
    }
}
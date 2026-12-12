using Microsoft.AspNetCore.Hosting;

namespace MVCprojectG02.Services;

public class AttachmentService : IAttachmentService
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AttachmentService> _logger;

    public AttachmentService(IWebHostEnvironment environment, ILogger<AttachmentService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
    {
        if (fileStream is null || !fileStream.CanRead || fileStream.Length == 0)
        {
            _logger.LogWarning("Upload rejected: the file is empty or unreadable.");
            return null;
        }

        if (fileStream.Length > MaxFileSize)
        {
            _logger.LogWarning("Upload rejected: the file is larger than 5 MB.");
            return null;
        }

        if (string.IsNullOrWhiteSpace(fileName))
        {
            _logger.LogWarning("Upload rejected: the file name is empty.");
            return null;
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            _logger.LogWarning("Upload rejected: extension {Extension} is not allowed.", extension);
            return null;
        }

        try
        {
            var folderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(folderPath);

            var newFileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(folderPath, newFileName);

            using var destination = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await fileStream.CopyToAsync(destination, ct);

            return newFileName;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save the uploaded file.");
            return null;
        }
    }

    public bool Delete(string fileName, string folderName)
    {
        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
            return false;

        try
        {
            var safeName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(GetFolderPath(folderName), safeName);

            if (!File.Exists(fullPath))
                return false;

            File.Delete(fullPath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete the file.");
            return false;
        }
    }

    public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
    {
        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
            return null;

        try
        {
            var safeName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(GetFolderPath(folderName), safeName);

            if (!File.Exists(fullPath))
                return null;

            var contentType = Path.GetExtension(safeName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read the file.");
            return null;
        }
    }

    private string GetFolderPath(string folderName)
    {
        return Path.Combine(_environment.ContentRootPath, folderName);
    }
}
using AndresLaTorre.Blog.Web.Services.Interfaces;

namespace AndresLaTorre.Blog.Web.Services;

public class ImageStorageService : IImageStorageService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ImageStorageService> _logger;
    private const string UploadFolder = "uploads/images";
    private const long MaxFileSize = 5 * 1024 * 1024;

    public ImageStorageService(IWebHostEnvironment environment, ILogger<ImageStorageService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string> SaveImageAsync(Stream imageStream, string fileName, string contentType)
    {
        if (imageStream.Length > MaxFileSize)
            throw new InvalidOperationException("File size exceeds the maximum allowed size of 5MB.");

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (!allowedTypes.Contains(contentType))
            throw new InvalidOperationException("Invalid file type. Only JPEG, PNG, GIF and WebP are allowed.");

        var uploadPath = Path.Combine(_environment.WebRootPath, UploadFolder);
        if (!Directory.Exists(uploadPath))
            Directory.CreateDirectory(uploadPath);

        var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var filePath = Path.Combine(uploadPath, uniqueFileName);

        using var fileStream = new FileStream(filePath, FileMode.Create);
        await imageStream.CopyToAsync(fileStream);

        _logger.LogInformation("Image saved: {FileName}", uniqueFileName);
        return $"/{UploadFolder}/{uniqueFileName}";
    }

    public Task DeleteImageAsync(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return Task.CompletedTask;

        var relativePath = imageUrl.TrimStart('/');
        var filePath = Path.Combine(_environment.WebRootPath, relativePath);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            _logger.LogInformation("Image deleted: {FilePath}", filePath);
        }

        return Task.CompletedTask;
    }
}

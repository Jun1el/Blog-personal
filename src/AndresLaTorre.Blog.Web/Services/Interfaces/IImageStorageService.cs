namespace AndresLaTorre.Blog.Web.Services.Interfaces;

public interface IImageStorageService
{
    Task<string> SaveImageAsync(Stream imageStream, string fileName, string contentType);
    Task DeleteImageAsync(string imageUrl);
}

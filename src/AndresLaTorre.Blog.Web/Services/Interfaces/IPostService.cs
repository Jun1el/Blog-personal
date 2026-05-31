using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.Services.Interfaces;

public interface IPostService
{
    Task<(IEnumerable<Post> Posts, int TotalCount)> GetPagedPostsAsync(
        int page, int pageSize, string? searchTerm = null, int? categoryId = null, bool onlyPublished = true);
    Task<Post?> GetPostBySlugAsync(string slug);
    Task<Post?> GetPostByIdAsync(int id);
    Task<Post> CreatePostAsync(Post post, IEnumerable<int> categoryIds);
    Task UpdatePostAsync(Post post, IEnumerable<int> categoryIds);
    Task DeletePostAsync(int id);
    Task<bool> SlugExistsAsync(string slug, int? excludePostId = null);
    string GenerateSlug(string title);
}

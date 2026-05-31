using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.Repositories.Interfaces;

public interface IPostRepository : IRepository<Post>
{
    Task<(IEnumerable<Post> Posts, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        int? categoryId = null,
        bool onlyPublished = true);

    Task<Post?> GetBySlugAsync(string slug);
    Task<Post?> GetWithDetailsAsync(int id);
}

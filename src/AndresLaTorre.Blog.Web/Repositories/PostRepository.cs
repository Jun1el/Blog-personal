using AndresLaTorre.Blog.Web.Data;
using AndresLaTorre.Blog.Web.Models;
using AndresLaTorre.Blog.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AndresLaTorre.Blog.Web.Repositories;

public class PostRepository : Repository<Post>, IPostRepository
{
    public PostRepository(ApplicationDbContext context) : base(context) { }

    public async Task<(IEnumerable<Post> Posts, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        int? categoryId = null,
        bool onlyPublished = true)
    {
        var query = _dbSet
            .Include(p => p.Author)
            .Include(p => p.PostCategories)
                .ThenInclude(pc => pc.Category)
            .Include(p => p.PostLikes)
            .AsQueryable();

        if (onlyPublished)
            query = query.Where(p => p.IsPublished);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(p => p.Title.Contains(searchTerm) ||
                                     (p.Excerpt != null && p.Excerpt.Contains(searchTerm)));

        if (categoryId.HasValue)
            query = query.Where(p => p.PostCategories.Any(pc => pc.CategoryId == categoryId.Value));

        var totalCount = await query.CountAsync();

        var posts = await query
            .OrderByDescending(p => p.PublishedAt ?? p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (posts, totalCount);
    }

    public async Task<Post?> GetBySlugAsync(string slug)
    {
        return await _dbSet
            .Include(p => p.Author)
            .Include(p => p.PostCategories)
                .ThenInclude(pc => pc.Category)
            .Include(p => p.PostLikes)
            .FirstOrDefaultAsync(p => p.Slug == slug);
    }

    public async Task<Post?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Author)
            .Include(p => p.PostCategories)
                .ThenInclude(pc => pc.Category)
            .Include(p => p.PostLikes)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}

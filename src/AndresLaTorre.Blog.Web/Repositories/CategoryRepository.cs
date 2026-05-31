using AndresLaTorre.Blog.Web.Data;
using AndresLaTorre.Blog.Web.Models;
using AndresLaTorre.Blog.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AndresLaTorre.Blog.Web.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Category?> GetBySlugAsync(string slug)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Slug == slug);
    }

    public async Task<IEnumerable<Category>> GetAllWithPostCountAsync()
    {
        return await _dbSet
            .Include(c => c.PostCategories)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}

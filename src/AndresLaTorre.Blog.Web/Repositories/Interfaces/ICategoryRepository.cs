using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.Repositories.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string slug);
    Task<IEnumerable<Category>> GetAllWithPostCountAsync();
}

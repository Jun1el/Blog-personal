using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.Services.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<Category?> GetCategoryBySlugAsync(string slug);
    Task<Category> CreateCategoryAsync(Category category);
    Task UpdateCategoryAsync(Category category);
    Task DeleteCategoryAsync(int id);
    Task<bool> SlugExistsAsync(string slug, int? excludeCategoryId = null);
}

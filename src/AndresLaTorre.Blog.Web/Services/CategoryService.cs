using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using AndresLaTorre.Blog.Web.Models;
using AndresLaTorre.Blog.Web.Repositories.Interfaces;
using AndresLaTorre.Blog.Web.Services.Interfaces;

namespace AndresLaTorre.Blog.Web.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllWithPostCountAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    public async Task<Category?> GetCategoryBySlugAsync(string slug)
    {
        return await _categoryRepository.GetBySlugAsync(slug);
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        category.Slug = GenerateSlug(category.Name);
        category.CreatedAt = DateTime.UtcNow;
        await _categoryRepository.AddAsync(category);
        await _categoryRepository.SaveChangesAsync();
        return category;
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        var existing = await _categoryRepository.GetByIdAsync(category.Id);
        if (existing == null) throw new InvalidOperationException("Category not found");

        existing.Name = category.Name;
        existing.Slug = GenerateSlug(category.Name);
        existing.Description = category.Description;

        _categoryRepository.Update(existing);
        await _categoryRepository.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null) throw new InvalidOperationException("Category not found");

        _categoryRepository.Remove(category);
        await _categoryRepository.SaveChangesAsync();
    }

    public async Task<bool> SlugExistsAsync(string slug, int? excludeCategoryId = null)
    {
        var exists = await _categoryRepository.AnyAsync(c => c.Slug == slug);
        if (!exists || !excludeCategoryId.HasValue) return exists;

        var category = await _categoryRepository.GetBySlugAsync(slug);
        return category != null && category.Id != excludeCategoryId.Value;
    }

    private static string GenerateSlug(string name)
    {
        var slug = name.ToLowerInvariant();
        var normalized = slug.Normalize(NormalizationForm.FormD);
        var chars = normalized
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
        slug = new string(chars.ToArray()).Normalize(NormalizationForm.FormC);
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", " ").Trim();
        slug = slug.Substring(0, Math.Min(slug.Length, 120));
        slug = Regex.Replace(slug, @"\s", "-");
        return slug;
    }
}

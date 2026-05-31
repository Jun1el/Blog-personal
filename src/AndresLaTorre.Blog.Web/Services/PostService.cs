using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using AndresLaTorre.Blog.Web.Models;
using AndresLaTorre.Blog.Web.Repositories.Interfaces;
using AndresLaTorre.Blog.Web.Services.Interfaces;

namespace AndresLaTorre.Blog.Web.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;

    public PostService(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public async Task<(IEnumerable<Post> Posts, int TotalCount)> GetPagedPostsAsync(
        int page, int pageSize, string? searchTerm = null, int? categoryId = null, bool onlyPublished = true)
    {
        return await _postRepository.GetPagedAsync(page, pageSize, searchTerm, categoryId, onlyPublished);
    }

    public async Task<Post?> GetPostBySlugAsync(string slug)
    {
        return await _postRepository.GetBySlugAsync(slug);
    }

    public async Task<Post?> GetPostByIdAsync(int id)
    {
        return await _postRepository.GetWithDetailsAsync(id);
    }

    public async Task<Post> CreatePostAsync(Post post, IEnumerable<int> categoryIds)
    {
        post.CreatedAt = DateTime.UtcNow;
        post.Slug = GenerateSlug(post.Title);

        foreach (var categoryId in categoryIds)
        {
            post.PostCategories.Add(new PostCategory { CategoryId = categoryId });
        }

        await _postRepository.AddAsync(post);
        await _postRepository.SaveChangesAsync();
        return post;
    }

    public async Task UpdatePostAsync(Post post, IEnumerable<int> categoryIds)
    {
        post.UpdatedAt = DateTime.UtcNow;
        post.Slug = GenerateSlug(post.Title);

        var existingPost = await _postRepository.GetWithDetailsAsync(post.Id);
        if (existingPost == null) throw new InvalidOperationException("Post not found");

        existingPost.Title = post.Title;
        existingPost.Content = post.Content;
        existingPost.Excerpt = post.Excerpt;
        existingPost.CoverImageUrl = post.CoverImageUrl;
        existingPost.IsPublished = post.IsPublished;
        existingPost.Slug = post.Slug;
        existingPost.UpdatedAt = post.UpdatedAt;

        if (post.IsPublished && existingPost.PublishedAt == null)
            existingPost.PublishedAt = DateTime.UtcNow;

        existingPost.PostCategories.Clear();
        foreach (var categoryId in categoryIds)
        {
            existingPost.PostCategories.Add(new PostCategory { CategoryId = categoryId });
        }

        _postRepository.Update(existingPost);
        await _postRepository.SaveChangesAsync();
    }

    public async Task DeletePostAsync(int id)
    {
        var post = await _postRepository.GetByIdAsync(id);
        if (post == null) throw new InvalidOperationException("Post not found");

        _postRepository.Remove(post);
        await _postRepository.SaveChangesAsync();
    }

    public async Task<bool> SlugExistsAsync(string slug, int? excludePostId = null)
    {
        var exists = await _postRepository.AnyAsync(p => p.Slug == slug);
        if (!exists || !excludePostId.HasValue) return exists;

        var post = await _postRepository.GetBySlugAsync(slug);
        return post != null && post.Id != excludePostId.Value;
    }

    public string GenerateSlug(string title)
    {
        var slug = title.ToLowerInvariant();
        slug = RemoveDiacritics(slug);
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", " ").Trim();
        slug = slug.Substring(0, Math.Min(slug.Length, 200));
        slug = Regex.Replace(slug, @"\s", "-");
        return slug;
    }

    private static string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var chars = normalized
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);
        return new string(chars.ToArray()).Normalize(NormalizationForm.FormC);
    }
}

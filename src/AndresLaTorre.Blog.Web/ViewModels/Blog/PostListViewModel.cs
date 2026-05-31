using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.ViewModels.Blog;

public class PostListViewModel
{
    public IEnumerable<Post> Posts { get; set; } = Enumerable.Empty<Post>();
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public IEnumerable<Category> Categories { get; set; } = Enumerable.Empty<Category>();
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
}

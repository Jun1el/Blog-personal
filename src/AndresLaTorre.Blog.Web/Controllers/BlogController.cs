using AndresLaTorre.Blog.Web.Services.Interfaces;
using AndresLaTorre.Blog.Web.ViewModels.Blog;
using Microsoft.AspNetCore.Mvc;

namespace AndresLaTorre.Blog.Web.Controllers;

public class BlogController : Controller
{
    private readonly IPostService _postService;
    private readonly ICategoryService _categoryService;
    private readonly IMarkdownService _markdownService;
    private readonly ILikeService _likeService;
    private const int PageSize = 9;

    public BlogController(
        IPostService postService,
        ICategoryService categoryService,
        IMarkdownService markdownService,
        ILikeService likeService)
    {
        _postService = postService;
        _categoryService = categoryService;
        _markdownService = markdownService;
        _likeService = likeService;
    }

    public async Task<IActionResult> Index(string? search, int? category, int page = 1)
    {
        var (posts, totalCount) = await _postService.GetPagedPostsAsync(page, PageSize, search, category);
        var categories = await _categoryService.GetAllCategoriesAsync();

        var viewModel = new PostListViewModel
        {
            Posts = posts,
            CurrentPage = page,
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize),
            SearchTerm = search,
            CategoryId = category,
            Categories = categories
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Detail(string slug)
    {
        var post = await _postService.GetPostBySlugAsync(slug);
        if (post == null || !post.IsPublished) return NotFound();

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var hasLiked = userId != null && await _likeService.HasUserLikedAsync(post.Id, userId);
        var likeCount = await _likeService.GetLikeCountAsync(post.Id);

        var viewModel = new PostDetailViewModel
        {
            Post = post,
            RenderedContent = _markdownService.ToHtml(post.Content),
            LikeCount = likeCount,
            HasLiked = hasLiked,
            IsAuthenticated = User.Identity?.IsAuthenticated ?? false
        };

        return View(viewModel);
    }
}

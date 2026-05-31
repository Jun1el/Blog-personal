using AndresLaTorre.Blog.Web.Services.Interfaces;
using AndresLaTorre.Blog.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;

namespace AndresLaTorre.Blog.Web.Controllers;

public class HomeController : Controller
{
    private readonly IPostService _postService;

    public HomeController(IPostService postService)
    {
        _postService = postService;
    }

    public async Task<IActionResult> Index()
    {
        var (posts, totalCount) = await _postService.GetPagedPostsAsync(1, 6);

        var viewModel = new HomeIndexViewModel
        {
            RecentPosts = posts,
            TotalPosts = totalCount
        };

        return View(viewModel);
    }

    public IActionResult About()
    {
        return View();
    }
}

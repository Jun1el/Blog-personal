using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.ViewModels.Home;

public class HomeIndexViewModel
{
    public IEnumerable<Post> RecentPosts { get; set; } = Enumerable.Empty<Post>();
    public int TotalPosts { get; set; }
}

using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.ViewModels.Blog;

public class PostDetailViewModel
{
    public Post Post { get; set; } = null!;
    public string RenderedContent { get; set; } = string.Empty;
    public int LikeCount { get; set; }
    public bool HasLiked { get; set; }
    public bool IsAuthenticated { get; set; }
}

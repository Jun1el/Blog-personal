using AndresLaTorre.Blog.Web.Models;

namespace AndresLaTorre.Blog.Web.Repositories.Interfaces;

public interface ILikeRepository : IRepository<PostLike>
{
    Task<PostLike?> GetByPostAndUserAsync(int postId, string userId);
    Task<int> GetLikeCountAsync(int postId);
    Task<bool> HasUserLikedAsync(int postId, string userId);
}

namespace AndresLaTorre.Blog.Web.Services.Interfaces;

public interface ILikeService
{
    Task<(bool liked, int likeCount)> ToggleLikeAsync(int postId, string userId);
    Task<int> GetLikeCountAsync(int postId);
    Task<bool> HasUserLikedAsync(int postId, string userId);
}

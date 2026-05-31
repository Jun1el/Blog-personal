using AndresLaTorre.Blog.Web.Models;
using AndresLaTorre.Blog.Web.Repositories.Interfaces;
using AndresLaTorre.Blog.Web.Services.Interfaces;

namespace AndresLaTorre.Blog.Web.Services;

public class LikeService : ILikeService
{
    private readonly ILikeRepository _likeRepository;

    public LikeService(ILikeRepository likeRepository)
    {
        _likeRepository = likeRepository;
    }

    public async Task<(bool liked, int likeCount)> ToggleLikeAsync(int postId, string userId)
    {
        var existingLike = await _likeRepository.GetByPostAndUserAsync(postId, userId);

        if (existingLike != null)
        {
            _likeRepository.Remove(existingLike);
            await _likeRepository.SaveChangesAsync();
            var count = await _likeRepository.GetLikeCountAsync(postId);
            return (false, count);
        }

        var newLike = new PostLike
        {
            PostId = postId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _likeRepository.AddAsync(newLike);
        await _likeRepository.SaveChangesAsync();
        var newCount = await _likeRepository.GetLikeCountAsync(postId);
        return (true, newCount);
    }

    public async Task<int> GetLikeCountAsync(int postId)
    {
        return await _likeRepository.GetLikeCountAsync(postId);
    }

    public async Task<bool> HasUserLikedAsync(int postId, string userId)
    {
        return await _likeRepository.HasUserLikedAsync(postId, userId);
    }
}

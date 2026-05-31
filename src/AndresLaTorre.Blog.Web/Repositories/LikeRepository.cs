using AndresLaTorre.Blog.Web.Data;
using AndresLaTorre.Blog.Web.Models;
using AndresLaTorre.Blog.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AndresLaTorre.Blog.Web.Repositories;

public class LikeRepository : Repository<PostLike>, ILikeRepository
{
    public LikeRepository(ApplicationDbContext context) : base(context) { }

    public async Task<PostLike?> GetByPostAndUserAsync(int postId, string userId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(pl => pl.PostId == postId && pl.UserId == userId);
    }

    public async Task<int> GetLikeCountAsync(int postId)
    {
        return await _dbSet.CountAsync(pl => pl.PostId == postId);
    }

    public async Task<bool> HasUserLikedAsync(int postId, string userId)
    {
        return await _dbSet.AnyAsync(pl => pl.PostId == postId && pl.UserId == userId);
    }
}

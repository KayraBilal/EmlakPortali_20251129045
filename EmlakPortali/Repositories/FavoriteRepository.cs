using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class FavoriteRepository : GenericRepository<Favorite>
    {
        public FavoriteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Favorite>> GetByUserAsync(string userId)
        {
            return await _context.Favorites
                .Include(f => f.Property).ThenInclude(p => p.City)
                .Include(f => f.Property).ThenInclude(p => p.District)
                .Include(f => f.Property).ThenInclude(p => p.Category)
                .Include(f => f.Property).ThenInclude(p => p.Photos)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.Created)
                .ToListAsync();
        }
    }
}

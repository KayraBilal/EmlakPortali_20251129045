using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class InquiryRepository : GenericRepository<Inquiry>
    {
        public InquiryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Inquiry>> GetAllWithPropertyAsync()
        {
            return await _context.Inquiries
                .Include(i => i.Property)
                .OrderByDescending(i => i.Created)
                .ToListAsync();
        }
    }
}

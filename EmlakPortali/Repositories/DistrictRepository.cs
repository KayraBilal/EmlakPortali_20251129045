using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class DistrictRepository : GenericRepository<District>
    {
        public DistrictRepository(AppDbContext context) : base(context)
        {
        }
    }
}

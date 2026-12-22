using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class FeatureRepository : GenericRepository<Feature>
    {
        public FeatureRepository(AppDbContext context) : base(context)
        {
        }
    }
}

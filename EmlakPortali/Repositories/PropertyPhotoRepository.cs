using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class PropertyPhotoRepository : GenericRepository<PropertyPhoto>
    {
        public PropertyPhotoRepository(AppDbContext context) : base(context)
        {
        }
    }
}

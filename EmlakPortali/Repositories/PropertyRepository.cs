using EmlakPortali.Models;
using EmlakPortali.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class PropertyRepository : GenericRepository<Property>
    {
        public PropertyRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Property>> GetAllWithDetailsAsync()
        {
            return await _context.Properties
                .Include(p => p.Category)
                .Include(p => p.City)
                .Include(p => p.District)
                .Include(p => p.Photos)
                .OrderByDescending(p => p.Created)
                .ToListAsync();
        }

        public async Task<Property> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Properties
                .Include(p => p.Category)
                .Include(p => p.City)
                .Include(p => p.District)
                .Include(p => p.User)
                .Include(p => p.PropertyFeatures).ThenInclude(pf => pf.Feature)
                .Include(p => p.Photos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Property>> GetByUserAsync(string userId)
        {
            return await _context.Properties
                .Include(p => p.Category)
                .Include(p => p.City)
                .Include(p => p.District)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.Created)
                .ToListAsync();
        }

        // vitrindeki arama ve filtreleme
        public async Task<List<Property>> SearchAsync(SearchModel model)
        {
            var query = _context.Properties
                .Include(p => p.Category)
                .Include(p => p.City)
                .Include(p => p.District)
                .Include(p => p.Photos)
                .Where(p => p.IsActive == true);

            if (!string.IsNullOrEmpty(model.Text))
            {
                query = query.Where(p => p.Title.Contains(model.Text) || p.ListingCode.Contains(model.Text) || p.Address.Contains(model.Text));
            }
            if (model.CategoryId > 0)
            {
                query = query.Where(p => p.CategoryId == model.CategoryId);
            }
            if (model.CityId > 0)
            {
                query = query.Where(p => p.CityId == model.CityId);
            }
            if (model.DistrictId > 0)
            {
                query = query.Where(p => p.DistrictId == model.DistrictId);
            }
            if (!string.IsNullOrEmpty(model.ListingType))
            {
                query = query.Where(p => p.ListingType == model.ListingType);
            }
            if (!string.IsNullOrEmpty(model.RoomCount))
            {
                query = query.Where(p => p.RoomCount == model.RoomCount);
            }
            if (model.MinPrice > 0)
            {
                query = query.Where(p => p.Price >= model.MinPrice);
            }
            if (model.MaxPrice > 0)
            {
                query = query.Where(p => p.Price <= model.MaxPrice);
            }

            if (model.Sort == "price_asc")
                query = query.OrderBy(p => p.Price);
            else if (model.Sort == "price_desc")
                query = query.OrderByDescending(p => p.Price);
            else if (model.Sort == "m2_desc")
                query = query.OrderByDescending(p => p.SquareMeters);
            else
                query = query.OrderByDescending(p => p.Created);

            return await query.ToListAsync();
        }

        public async Task UpdateFeaturesAsync(int propertyId, List<int> featureIds)
        {
            var oldFeatures = _context.PropertyFeatures.Where(pf => pf.PropertyId == propertyId);
            _context.PropertyFeatures.RemoveRange(oldFeatures);

            if (featureIds != null)
            {
                foreach (var featureId in featureIds.Distinct())
                {
                    _context.PropertyFeatures.Add(new PropertyFeature { PropertyId = propertyId, FeatureId = featureId });
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}

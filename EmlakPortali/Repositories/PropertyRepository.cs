/*
  BU DOSYA NE İŞE YARAR? (Repositories/PropertyRepository.cs — İLANLARA ÖZEL ARŞİV GÖREVLİSİ)
  -------------------------------------------------------------------------------------------
  GenericRepository'nin bütün yeteneklerini miras alır; üstüne ilanlara özel işler ekler:
  - İlanları çekerken yanında Kategori, İl, İlçe ve Donanım Özelliklerini de (Include ile) getirir.
  - Arama kutusuna yazılan kelimeye, kategoriye veya Satılık/Kiralık seçimine göre filtreleme yapar.
  - Bir ilanın seçili özelliklerini (otopark, asansör vb.) günceller.
*/
using EmlakPortali.Data;
using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public interface IPropertyRepository : IRepository<Property>
    {
        Task<List<Property>> GetAllWithDetailsAsync(string? search = null, int? categoryId = null, string? listingType = null);
        Task<Property?> GetByIdWithDetailsAsync(int id);
        Task UpdatePropertyFeaturesAsync(int propertyId, List<int> featureIds);
    }

    public class PropertyRepository : GenericRepository<Property>, IPropertyRepository
    {
        public PropertyRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Property>> GetAllWithDetailsAsync(string? search = null, int? categoryId = null, string? listingType = null)
        {
            var query = _context.Properties
                .Include(p => p.Category)
                .Include(p => p.City)
                .Include(p => p.District)
                .Include(p => p.PropertyFeatures)
                    .ThenInclude(pf => pf.Feature)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(term) ||
                    p.ListingCode.ToLower().Contains(term) ||
                    p.Address.ToLower().Contains(term));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(listingType))
            {
                query = query.Where(p => p.ListingType == listingType);
            }

            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }

        public async Task<Property?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Properties
                .Include(p => p.Category)
                .Include(p => p.City)
                .Include(p => p.District)
                .Include(p => p.PropertyFeatures)
                    .ThenInclude(pf => pf.Feature)
                .Include(p => p.Inquiries)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdatePropertyFeaturesAsync(int propertyId, List<int> featureIds)
        {
            var existing = await _context.PropertyFeatures
                .Where(pf => pf.PropertyId == propertyId)
                .ToListAsync();

            _context.PropertyFeatures.RemoveRange(existing);

            foreach (var fid in featureIds.Distinct())
            {
                _context.PropertyFeatures.Add(new PropertyFeature
                {
                    PropertyId = propertyId,
                    FeatureId = fid
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}

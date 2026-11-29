/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI İŞÇİSİ (Repository Katmanı)
  BU DOSYA NE İŞE YARAR? (Repositories/PropertyRepository.cs — İLANLARA ÖZEL ARŞİV GÖREVLİSİ)
  -------------------------------------------------------------------------------------------
  GenericRepository<Property>'nin bütün metotlarını miras alır; üstüne ilanlara özel
  Include (ilişkili tabloları birleştirme), arama/filtreleme ve özellik güncelleme ekler.
*/
using EmlakPortali.Data;
using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    // İlanlara özel ek metotların sözleşmesi
    public interface IPropertyRepository : IRepository<Property>
    {
        Task<List<Property>> GetAllWithDetailsAsync(string? search = null, int? categoryId = null, string? listingType = null);
        Task<Property?> GetByIdWithDetailsAsync(int id);
        Task UpdatePropertyFeaturesAsync(int propertyId, List<int> featureIds);
    }

    // GenericRepository<Property> sınıfından miras alır (yani temel CRUD metotları zaten hazır gelir!)
    public class PropertyRepository : GenericRepository<Property>, IPropertyRepository
    {
        public PropertyRepository(AppDbContext context) : base(context)
        {
        }

        // İlanları Kategori, İl, İlçe ve Özellikleriyle birlikte getirir + arama/filtreleme yapar
        public async Task<List<Property>> GetAllWithDetailsAsync(string? search = null, int? categoryId = null, string? listingType = null)
        {
            // Include(...) = SQL'deki JOIN işlemidir!
            // Normalde Property tablosunda sadece CategoryId=1 yazar; Include sayesinde "Konut / Daire" adını da alırız.
            var query = _context.Properties
                .Include(p => p.Category)
                .Include(p => p.City)
                .Include(p => p.District)
                .Include(p => p.PropertyFeatures)
                    .ThenInclude(pf => pf.Feature) // Ara tablodan gerçek Feature adına geçer
                .AsQueryable();

            // Arama kutusuna bir kelime yazıldıysa Başlık, İlan Kodu veya Adres içinde ara
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(term) ||
                    p.ListingCode.ToLower().Contains(term) ||
                    p.Address.ToLower().Contains(term));
            }

            // Kategori seçildiyse sadece o kategorideki ilanları filtrele
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // Satılık veya Kiralık seçildiyse ona göre filtrele
            if (!string.IsNullOrWhiteSpace(listingType))
            {
                query = query.Where(p => p.ListingType == listingType);
            }

            // En yeni eklenen ilan en üstte görünecek şekilde (OrderByDescending) sırala ve listeyi döndür
            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }

        // Tek bir ilanı tüm detayları, özellikleri ve o ilana gelen müşteri talepleriyle (Inquiries) getirir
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

        // Bir ilanın seçili donanım özelliklerini (Otopark, Asansör vb.) günceller
        public async Task UpdatePropertyFeaturesAsync(int propertyId, List<int> featureIds)
        {
            // Önce bu ilanın eski özellik eşleşmelerini bul ve temizle
            var existing = await _context.PropertyFeatures
                .Where(pf => pf.PropertyId == propertyId)
                .ToListAsync();

            _context.PropertyFeatures.RemoveRange(existing);

            // Sonra formda işaretlenen yeni özelliklerin her birini ara tabloya ekle
            foreach (var fid in featureIds.Distinct())
            {
                _context.PropertyFeatures.Add(new PropertyFeature
                {
                    PropertyId = propertyId,
                    FeatureId = fid
                });
            }

            await _context.SaveChangesAsync(); // Değişiklikleri SQL Server'a kaydet
        }
    }
}

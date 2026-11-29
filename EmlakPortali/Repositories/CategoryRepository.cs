/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI İŞÇİSİ (Repository Katmanı)
  BU DOSYA NE İŞE YARAR? (Repositories/CategoryRepository.cs — KATEGORİLERE ÖZEL ARŞİV GÖREVLİSİ)
  -----------------------------------------------------------------------------------------------
  GenericRepository'ye ek olarak her kategorinin (Konut, Villa, Arsa vb.) içinde kaç tane
  ilan olduğunu sayıp Dashboard ve Kategori Yönetimi sayfalarına hazır olarak verir.
*/
using EmlakPortali.Data;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<CategorySummaryViewModel>> GetCategoriesWithCountAsync();
    }

    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<CategorySummaryViewModel>> GetCategoriesWithCountAsync()
        {
            return await _context.Categories
                .Select(c => new CategorySummaryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    IconClass = c.IconClass,
                    IsActive = c.IsActive,
                    PropertyCount = c.Properties.Count()
                })
                .OrderByDescending(c => c.PropertyCount)
                .ToListAsync();
        }
    }
}

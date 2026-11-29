/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI İŞÇİSİ (Repository Katmanı)
  BU DOSYA NE İŞE YARAR? (Repositories/GenericRepository.cs — ORTAK VERİTABANI İŞÇİSİ)
  ------------------------------------------------------------------------------------
  Kısaca: ARŞİV GÖREVLİSİDİR. AppDbContext telefonunu eline alıp SQL Server ile konuşur.
  Her tablo için ayrı ayrı Ekle/Sil/Güncelle yazmamak için <T> (Genel) tipinde yazılmıştır.
*/
using System.Linq.Expressions;
using EmlakPortali.Data;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    // IRepository<T> sözleşmesindeki bütün metotların gerçek kodlarını burada yazıyoruz
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context; // SQL Server tercümanı (bağlantı)
        protected readonly DbSet<T> _dbSet;       // O an işlem yapılan tablo (örn. Properties veya Categories)

        // Yapıcı metot: Sisteme kayıtlı AppDbContext'i alır ve ilgili tabloyu (_dbSet) seçer
        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        // async / await = Veritabanı cevabı gelene kadar siteyi dondurmadan asenkron bekler
        // ToListAsync() = SQL'deki "SELECT * FROM Tablo" komutunun karşılığıdır
        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        // Where(predicate) = SQL'deki "SELECT * FROM Tablo WHERE ..." şartlı arama karşılığı
        public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        // FindAsync(id) = Primary Key (Id) numarasına göre tek bir satır bulur
        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        // AddAsync + SaveChangesAsync = SQL'deki "INSERT INTO ..." (Yeni satır ekle ve kaydet)
        public virtual async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync(); // SaveChangesAsync() demeden veritabanına kesin yazılmaz!
        }

        // Update + SaveChangesAsync = SQL'deki "UPDATE ..." (Kaydı güncelle ve kaydet)
        public virtual async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        // Remove + SaveChangesAsync = SQL'deki "DELETE FROM ..." (Kaydı sil ve kaydet)
        public virtual async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        // CountAsync = SQL'deki "SELECT COUNT(*)" (Kaç satır var sayar)
        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            if (predicate == null)
                return await _dbSet.CountAsync();
            return await _dbSet.CountAsync(predicate);
        }
    }
}

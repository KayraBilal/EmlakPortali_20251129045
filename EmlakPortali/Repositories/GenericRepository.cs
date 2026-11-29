/*
  BU DOSYA NE İŞE YARAR? (Repositories/GenericRepository.cs — ORTAK VERİTABANI İŞÇİSİ)
  ------------------------------------------------------------------------------------
  Kısaca: ARŞİV GÖREVLİSİDİR. Controller doğrudan SQL Server ile uğraşmasın ve her tablo
  (İlan, Kategori, Kullanıcı, Şehir) için aynı Ekle/Sil/Güncelle/Listele kodlarını tekrar
  tekrar yazmayalım diye yazılmış ortak sınıftır. Buradaki <T> yerine hangi tablo gelirse
  onun veritabanı işlemlerini otomatik yapar.
*/
using System.Linq.Expressions;
using EmlakPortali.Data;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            if (predicate == null)
                return await _dbSet.CountAsync();
            return await _dbSet.CountAsync(predicate);
        }
    }
}

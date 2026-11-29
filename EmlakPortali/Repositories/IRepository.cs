/*
  BU DOSYA NE İŞE YARAR? (Repositories/IRepository.cs — ARŞİV GÖREVLİSİNİN İŞ LİSTESİ)
  ------------------------------------------------------------------------------------
  Repository deseninin sözleşmesidir (Interface). Her tablo için hangi temel işlemlerin
  (Hepsini Getir, ID ile Bul, Ekle, Güncelle, Sil, Say) zorunlu olarak bulunacağını listeler.
  Asıl kodları GenericRepository.cs dosyasının içindedir.
*/
using System.Linq.Expressions;

namespace EmlakPortali.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    }
}

/*
  KULLANILAN DİL: C# (C-Sharp) | KATMAN: VERİTABANI İŞÇİSİ (Repository Katmanı)
  BU DOSYA NE İŞE YARAR? (Repositories/IRepository.cs — ARŞİV GÖREVLİSİNİN İŞ LİSTESİ)
  ------------------------------------------------------------------------------------
  Repository deseninin sözleşmesidir (Interface). Asıl kodları GenericRepository.cs içindedir.
*/
using System.Linq.Expressions;

namespace EmlakPortali.Repositories
{
    // <T> where T : class = "T yerine herhangi bir veritabanı tablo sınıfı (Property, Category vb.) gelebilir"
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();                                         // Tablodaki tüm kayıtları listele
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);        // Şarta uyan kayıtları bul (Where gibi)
        Task<T?> GetByIdAsync(int id);                                       // ID numarasına göre tek kayıt bul
        Task AddAsync(T entity);                                             // Yeni kayıt ekle
        Task UpdateAsync(T entity);                                          // Var olan kaydı güncelle
        Task DeleteAsync(T entity);                                          // Kaydı sil
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);   // Toplam kayıt sayısını bul
    }
}

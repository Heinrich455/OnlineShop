using OnlineShop.Db.Models;

namespace OnlineShop.Db.Interfaces
{
    public interface IBooksStorage
    {
        Task<bool> AddAsync(Book book);
        Task<bool> SaveChangesAsync(Book book);
        Task<bool> DeleteByIdAsync(int bookId);
        Task<List<Book>> GetAllAsync();
        Task<Book?> TryGetByIdAsync(int id);
        Task<List<Book>> TryGetByListBooksIdAsync(List<int> ids);
        Task<List<Book>> TryGetByListBooksAsync(List<Book> books);
    }
}
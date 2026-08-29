using OnlineShop.Db.Models;

namespace OnlineShop.Db.Interfaces
{
    public interface IComparisonStorage
    {
        Task<UserComparison?> TryGetByUserIdAsync(int userId);
        Task<bool> AddComparisonBookByUserIdAndBookIdAsync(int userId, int bookId);
        Task<UserComparison> GetOrCreateByUserIdAsync(int userId);
        Task<bool> ClearByUserIdAsync(int userId);
        Task<bool> RemoveComparisonBookByUserIdAndBookIdAsync(int userId, int bookId);
        Task<bool> DeleteByUserIdAsync(int userId);
    }
}
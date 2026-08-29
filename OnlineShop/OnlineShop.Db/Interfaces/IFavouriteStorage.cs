using OnlineShop.Db.Models;

namespace OnlineShop.Db.Interfaces
{
    public interface IFavouriteStorage
    {
        Task<bool> AddFavouriteBookByUserIdAsync(int userId, Book book);
        Task<UserFavourite> GetOrCreateByUserIdAsync(int userId);
        Task<bool> ClearByUserIdAsync(int userId);
        Task<bool> RemoveFavouriteBookByUserIdAndBookIdAsync(int userId, int bookId);
        Task<UserFavourite?> TryGetByUserIdAsync(int userId);
        Task<bool> DeleteByUserIdAsync(int userId);
    }
}
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Interfaces
{
    public interface IBasketsStorage
    {
        Task<bool> AddAsync(Basket basket);
        Task<bool> AddBookToBasketAsync(Basket basket, Book book);
        Task<bool> ClearByIdAsync(int id);
        Task<bool> RemoveBookToBasketAsync(Basket basket, Book book);
        Task<bool> RemovePositionByIdAsync(Basket basket, PositionInBasket position);
        Task<bool> SaveChangesAsync(Basket newBasket);
        Task<Basket?> TryGetByUserIdAsync(int userId); 
        Task<Basket?> TryGetByAnonymousIdAsync(string anonymousId);
        Task<Basket?> TryGetByIdAsync(int id);
        Task<bool> DeleteByUserIdAsync(int userId);
        Task<bool> DeleteByIdAsync(int Id);
        Task<bool> TransferPositionsFromAnonymousBasketToAuthorizedUserBasketAsync(Basket anonymousBasket, Basket authorizedUserBasket);
    }
}
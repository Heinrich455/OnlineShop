using OnlineShop.Db.Models;

namespace OnlineShop.Db.Interfaces
{
    public interface IOrdersStorage
    {
        Task<List<Order>> GetAllAsync();
        Task<bool> AddAsync(Order order);
        Task<Order?> TryGetByIdAsync(int orderId);
        Task<bool> SaveChangesAsync(Order order);
    }
}
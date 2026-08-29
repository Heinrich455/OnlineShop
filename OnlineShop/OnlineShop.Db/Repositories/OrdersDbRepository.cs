using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Repositories
{
    public class OrdersDbRepository(DatabaseContext databaseContext) : IOrdersStorage
    {
        private readonly DatabaseContext databaseContext = databaseContext;
        public async Task<List<Order>> GetAllAsync()
        {
            try
            {
               return await databaseContext.Orders.Include(x => x.OrderItems).ToListAsync();
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return [];
            }
        }
        public async Task<bool> AddAsync(Order order)
        {
            try
            {
                databaseContext.Orders.Add(order);
                return await SaveChangesAsync(order);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<Order?> TryGetByIdAsync(int id)
        {
            try
            {
                return await databaseContext.Orders.Include(x => x.OrderItems).FirstOrDefaultAsync(x => x.Id == id);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return null;
            }
        }
        public async Task<bool> SaveChangesAsync(Order newOrder)
        {
            try
            {
                return await databaseContext.SaveChangesAsync() > 0;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Repositories
{
    public class ComparisonsDbRepository(DatabaseContext databaseContext) : IComparisonStorage
    {
        private readonly DatabaseContext databaseContext = databaseContext;
        public async Task<UserComparison?> TryGetByUserIdAsync(int userId)
        {
            try
            {
                return await databaseContext.UserComparisons.FirstOrDefaultAsync(x => x.UserId == userId);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return null;
            }
        }
        public async Task<UserComparison> GetOrCreateByUserIdAsync(int userId)
        {
            try
            {
                var userComparison = await TryGetByUserIdAsync(userId);

                if (userComparison == null)
                {
                    userComparison = new UserComparison()
                    {
                        UserId = userId,
                        BooksId = []
                    };
                    databaseContext.UserComparisons.Add(userComparison);
                    await databaseContext.SaveChangesAsync();
                }

                return userComparison;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                throw;
            }
        }
        public async Task<bool> ClearByUserIdAsync(int userId)
        {
            try
            {
                var usersComparison = await TryGetByUserIdAsync(userId);
                if (usersComparison == null) return false;

                usersComparison.BooksId.Clear();
                return await databaseContext.SaveChangesAsync() > 0;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> AddComparisonBookByUserIdAndBookIdAsync(int userId, int bookId)
        {
            try
            {
                var userComparison = await GetOrCreateByUserIdAsync(userId);

                if (!userComparison.BooksId.Any(id => id == bookId))
                {
                    userComparison.BooksId.Add(bookId);
                    return await databaseContext.SaveChangesAsync() > 0;
                }

                return true;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> RemoveComparisonBookByUserIdAndBookIdAsync(int userId, int bookId)
        {
            try
            {
                var userComprasion = await GetOrCreateByUserIdAsync(userId);
                var existsId = userComprasion.BooksId.FirstOrDefault(Id => Id == bookId);

                if (existsId == 0) return false;

                if (userComprasion.BooksId.Count == 1) return await ClearByUserIdAsync(userId);
                else userComprasion.BooksId.Remove(existsId);

                return await databaseContext.SaveChangesAsync() > 0;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло  исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> DeleteByUserIdAsync(int userId)
        {
            try
            {
                var userComprasion = await TryGetByUserIdAsync(userId);
                if (userComprasion == null) return false;

                databaseContext.UserComparisons.Remove(userComprasion);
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
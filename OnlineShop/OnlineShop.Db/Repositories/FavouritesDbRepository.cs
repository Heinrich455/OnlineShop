using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Repositories
{
    public class FavouritesDbRepository(DatabaseContext databaseContext) : IFavouriteStorage
    {
        private readonly DatabaseContext databaseContext = databaseContext;
        public async Task<UserFavourite?> TryGetByUserIdAsync(int userId)
        {
            try
            {
                return await databaseContext.UserFavourites.Include(x => x.Books).FirstOrDefaultAsync(x => x.UserId == userId);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return null;
            }
        }
        public async Task<UserFavourite> GetOrCreateByUserIdAsync(int userId)
        {
            try
            {
                var userFavourite = await TryGetByUserIdAsync(userId);

                if (userFavourite == null)
                {
                    userFavourite = new UserFavourite()
                    {
                        UserId = userId,
                        Books = []
                    };

                    databaseContext.UserFavourites.Add(userFavourite);
                    await databaseContext.SaveChangesAsync();
                }

                return userFavourite;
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
                var favourite = await TryGetByUserIdAsync(userId);
                if (favourite == null) return false;

                favourite.Books.Clear();
                return await databaseContext.SaveChangesAsync() > 0;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> AddFavouriteBookByUserIdAsync(int userId, Book book)
        {
            try
            {
                var userFavourite = await GetOrCreateByUserIdAsync(userId);

                if (!userFavourite.Books.Any(b => b.Id == book.Id))
                {
                    userFavourite.Books.Add(book);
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
        public async Task<bool> RemoveFavouriteBookByUserIdAndBookIdAsync(int userId, int bookId)
        {
            try
            {
                var userFavourite = await GetOrCreateByUserIdAsync(userId);

                var index = userFavourite.Books.FindIndex(Book => Book.Id == bookId);

                if (index == -1) return false;

                if (userFavourite.Books.Count == 1) return await ClearByUserIdAsync(userId);
                else userFavourite.Books.RemoveAt(index);

                return await databaseContext.SaveChangesAsync() > 0;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> DeleteByUserIdAsync(int userId)
        {
            try
            {
                var userFavourite = await TryGetByUserIdAsync(userId);
                if (userFavourite == null) return false;

                databaseContext.UserFavourites.Remove(userFavourite);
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
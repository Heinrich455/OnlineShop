using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Repositories
{
    public class BooksDbRepository(DatabaseContext databaseContext) : IBooksStorage
    {
        private readonly DatabaseContext databaseContext = databaseContext;
        public async Task<List<Book>>  GetAllAsync()
        {
            try
            {
                return await databaseContext.Books.ToListAsync();
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return [];
            }
        }
        public async Task<Book?> TryGetByIdAsync(int id)
        {
            try
            {
                return await databaseContext.Books.FirstOrDefaultAsync(x => x.Id == id);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return null;
            }
        }
        public async Task<List<Book>> TryGetByListBooksIdAsync(List <int> ids)
        {
            try
            { 
                return await databaseContext.Books.Where(book => book != null && ids.Contains(book.Id)).ToListAsync();  
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return [];
            }
        }
        public async Task<List<Book>> TryGetByListBooksAsync(List<Book> books)
        {
            try
            {
                return await databaseContext.Books.Where(book => book != null && books.Contains(book)).ToListAsync();
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return [];
            }
        }
        public async Task<bool> AddAsync(Book book)
        {
            try
            {
                databaseContext.Books.Add(book);
                return await SaveChangesAsync(book);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task <bool> DeleteByIdAsync(int bookId)
        {
            try
            {
                var book = databaseContext.Books.Find(bookId);
                if (book == null) return false;

                databaseContext.Books.Remove(book);
                return await SaveChangesAsync(book);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> SaveChangesAsync(Book book)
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
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Repositories
{
    public class BasketsDbRepository(DatabaseContext databaseContext) : IBasketsStorage
    {
        private readonly DatabaseContext databaseContext = databaseContext;
        public async Task<Basket?> TryGetByUserIdAsync(int userId)
        {
            try
            {
                return await databaseContext.Baskets.Include(x => x.PositionsInBasket)
                    .ThenInclude(x => x.Book).FirstOrDefaultAsync(x => x.UserId == userId);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return null;
            }
        }
        public async Task<Basket?> TryGetByAnonymousIdAsync(string anonymousId)
        {
            try
            {
                return await databaseContext.Baskets.Include(x => x.PositionsInBasket)
                    .ThenInclude(x => x.Book).FirstOrDefaultAsync(x => x.AnonymousId == anonymousId);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return null;
            }
        }
        public async Task<bool> AddBookToBasketAsync(Basket basket, Book book)
        {
            try
            {
                var positionsInBasket = basket.PositionsInBasket;
                var positionInBasket = positionsInBasket.FirstOrDefault(position => position.Book.Id == book.Id);

                if (positionInBasket != null) positionInBasket.Quantity++;

                else positionsInBasket.Add(new() { Book = book, Quantity = 1 });

                return await SaveChangesAsync(basket);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> RemoveBookToBasketAsync(Basket basket, Book book)
        {
            try
            {
                var positionsInBasket = basket.PositionsInBasket;
                var positionInBasket = positionsInBasket.First(position => position.Book.Id == book.Id);

                if (positionInBasket.Quantity == 1 && positionsInBasket.Count == 1) return await ClearByIdAsync(basket.Id);

                else
                {
                    if (positionInBasket.Quantity == 1 && positionsInBasket.Count > 1)
                        await RemovePositionByIdAsync(basket, positionInBasket);

                    else positionInBasket.Quantity--;

                    return await SaveChangesAsync(basket);
                }
            }

            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Возникло исключение с null {ex.Message}");
                return false;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> RemovePositionByIdAsync(Basket basket, PositionInBasket position)
        {
            try
            {
                basket.PositionsInBasket.Remove(position);
                return await SaveChangesAsync(basket);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> AddAsync(Basket basket)
        {
            try
            {
                databaseContext.Baskets.Add(basket);
                return await SaveChangesAsync(basket);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> ClearByIdAsync(int id)
        {
            try
            {
                var basket = await TryGetByIdAsync(id);
                if (basket == null) return false;

                basket.PositionsInBasket.Clear();
                return await SaveChangesAsync(basket);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> SaveChangesAsync(Basket newBasket)
        {
            try
            {
                newBasket.LastModifiedDateTime = DateTime.Now;
                return await databaseContext.SaveChangesAsync() > 0;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<Basket?> TryGetByIdAsync(int id)
        {
            try
            {
                return await databaseContext.Baskets.Include(x => x.PositionsInBasket)
                    .ThenInclude(x => x.Book).FirstOrDefaultAsync(x => x.Id == id);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return null;
            }
        }
        public async Task<bool> DeleteByUserIdAsync(int userId)
        {
            try
            {
                var basket = await TryGetByUserIdAsync(userId);
                if (basket == null) return false;

                databaseContext.Baskets.Remove(basket); 
                return await databaseContext.SaveChangesAsync() > 0;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
        public async Task<bool> DeleteByIdAsync(int basketId)
        {
            try
            {
                var basket = await TryGetByIdAsync(basketId);
                if (basket == null) return false;

                databaseContext.Baskets.Remove(basket); 
                return await databaseContext.SaveChangesAsync() > 0;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }

        public async Task<bool> TransferPositionsFromAnonymousBasketToAuthorizedUserBasketAsync(Basket anonymousBasket, Basket authorizedUserBasket)
        {
            try
            {
                   var positions = anonymousBasket.PositionsInBasket.Select(pos => new PositionInBasket
                   {
                       BookId = pos.BookId,
                       Quantity = pos.Quantity,
                       BasketId = authorizedUserBasket.Id
                   });

                   foreach (var position in positions)
                   {
                       if(!authorizedUserBasket.PositionsInBasket.Any(p => p.BookId == position.BookId))
                       {
                           authorizedUserBasket.PositionsInBasket.Add(position);
                       }
                   } 
                 
                return await SaveChangesAsync(authorizedUserBasket);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение {ex.Message}");
                return false;
            }
        }
    }
}
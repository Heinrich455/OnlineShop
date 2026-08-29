using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.Controllers
{
    [Authorize]
    public class FavouritesController(IBooksStorage booksStorage, IFavouriteStorage favouriteBooksStorage, UserManager<User> userManager) : Controller
    { 
        private readonly IBooksStorage booksStorage = booksStorage;
        private readonly IFavouriteStorage favouriteBooksStorage = favouriteBooksStorage;
        private readonly UserManager<User> userManager = userManager;

        public async Task <IActionResult> Index()
        {
            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;
             
            var userFavourite = await favouriteBooksStorage.GetOrCreateByUserIdAsync(userId);
            var books = await booksStorage.TryGetByListBooksAsync(userFavourite.Books);

            return View(books.ToBookForDisplayViewModels());
        }
        public async Task <IActionResult> Add(int bookId)
        {
            var book = await booksStorage.TryGetByIdAsync(bookId);
            if (book == null)
                return NotFound($"Книга с Id - \"{bookId}\" не найдена.");

            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;

            var userFavourite = await favouriteBooksStorage.GetOrCreateByUserIdAsync(userId);
            if (userFavourite == null)
                return NotFound("Хранилище избранного не найдено.");

            await favouriteBooksStorage.AddFavouriteBookByUserIdAsync(userId, book);
            return RedirectToAction(nameof(Index));
        }
        public async Task <IActionResult> Remove(int bookId)
        {
            var book = await booksStorage.TryGetByIdAsync(bookId);
            if (book == null)
                return NotFound($"Книга с Id - \"{bookId}\" не найдена.");

            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;

            var userFavourite = await favouriteBooksStorage.TryGetByUserIdAsync(userId);
            if (userFavourite == null)
                return NotFound("Хранилище избранного не найдено.");

            await favouriteBooksStorage.RemoveFavouriteBookByUserIdAndBookIdAsync(userId, bookId);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Clear()
        {
            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;

            var userFavourite = await favouriteBooksStorage.TryGetByUserIdAsync(userId);
            if (userFavourite == null)
                return NotFound("Хранилище избранного не найдено.");

            await favouriteBooksStorage.ClearByUserIdAsync(userId);
            return RedirectToAction(nameof(Index));
        }
        public async Task <IActionResult> AddToBasket(int bookId)
        {
            var book = await booksStorage.TryGetByIdAsync(bookId);
            if (book == null)
                return NotFound($"Книга с Id - \"{bookId}\" не найдена.");

            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;

            var userFavourite = await favouriteBooksStorage.TryGetByUserIdAsync(userId);
            if (userFavourite == null)
                return NotFound("Хранилище избранного не найдено.");

            await favouriteBooksStorage.RemoveFavouriteBookByUserIdAndBookIdAsync(userId, bookId);

            return RedirectToAction(nameof(BasketController.AddBook), nameof(Basket), new { bookId });
        }
    }
}
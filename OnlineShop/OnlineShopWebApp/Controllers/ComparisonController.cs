using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.Controllers
{
    [Authorize]
    public class ComparisonController(IComparisonStorage comparisonStorage, IBooksStorage booksStorage, UserManager<User> userManager) : Controller
    {
        private readonly IComparisonStorage comparisonStorage = comparisonStorage;
        private readonly IBooksStorage booksStorage = booksStorage;
        private readonly UserManager<User> userManager = userManager;
        public async Task <IActionResult> Index()
        {
            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id; 

            var userComparison = await comparisonStorage.GetOrCreateByUserIdAsync(userId);
            var books = await booksStorage.TryGetByListBooksIdAsync(userComparison.BooksId);

            return View(books.ToBookForDisplayViewModels());
        }
        public async Task<IActionResult> Add(int bookId)
        {
            var book = await booksStorage.TryGetByIdAsync(bookId);
            if (book == null)
                return NotFound($"Книга с Id - \"{bookId}\" не найдена.");

            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;
             
            var currentComparison = await comparisonStorage.GetOrCreateByUserIdAsync(userId);
            if (currentComparison.BooksId.Count >= 3)
            {
                TempData["ErrorMessage"] = "Нельзя сравнить больше трех книг.";
                return RedirectToAction(nameof(Index));
            }

            await comparisonStorage.AddComparisonBookByUserIdAndBookIdAsync(userId, bookId);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Remove(int bookId)
        {
            var book = await booksStorage.TryGetByIdAsync(bookId);
            if (book == null)
                return NotFound($"Книга с Id - \"{bookId}\" не найдена.");

            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;

            var userComparison = await comparisonStorage.TryGetByUserIdAsync(userId);
            if (userComparison == null)
                return NotFound("Хранилище сравнений не найдено.");

            await comparisonStorage.RemoveComparisonBookByUserIdAndBookIdAsync(userId, bookId);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Clear()
        {
            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;

            var userComparison = await comparisonStorage.TryGetByUserIdAsync(userId);
            if(userComparison == null)
                return NotFound("Хранилище сравнений не найдено.");

            await comparisonStorage.ClearByUserIdAsync(userId);
            return RedirectToAction(nameof(Index));
        }
    }
}
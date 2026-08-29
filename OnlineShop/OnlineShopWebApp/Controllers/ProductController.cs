using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController(IBooksStorage booksStorage) : Controller
    {
        private readonly IBooksStorage booksStorage = booksStorage;
        public async Task<IActionResult> ShowProduct(int id)
        {
            var book = await booksStorage.TryGetByIdAsync(id);

            if (book == null)
                return NotFound($"Книга с Id - \"{id}\" не найдена.");

            return View(book.ToBookForDisplayViewModel()); 
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.ViewModels;
using System.Diagnostics;

namespace OnlineShopWebApp.Controllers
{
    public class HomeController(ILogger<HomeController> logger, IBooksStorage booksStorage) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;
        private readonly IBooksStorage _booksStorage = booksStorage;
        public async Task <IActionResult> Index()
        {
            var books = await _booksStorage.GetAllAsync();
            return View(books.ToBookForDisplayViewModels());
        }

        [HttpPost]
        public async Task<IActionResult> Index(string searchString)
        {
            var books = await _booksStorage.GetAllAsync();

            if (!string.IsNullOrEmpty(searchString)) 
                books = [.. books.Where(book => book.Name!.Contains(searchString, StringComparison.CurrentCultureIgnoreCase))];

            bool haveAnyBooks = books.Count != 0;
            ViewBag.haveAnyBooks = haveAnyBooks;

            return View(books.ToBookForDisplayViewModels());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
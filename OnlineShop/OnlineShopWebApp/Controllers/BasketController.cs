using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NuGet.ContentModel;
using OnlineShop.Db.Helpers;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.Controllers
{
    public class BasketController(IBasketsStorage basketStorage, IBooksStorage booksStorage, UserManager<User> userManager) : Controller
    {
        private readonly IBasketsStorage basketStorage = basketStorage;
        private readonly IBooksStorage booksStorage = booksStorage;
        private readonly UserManager<User> userManager = userManager;
        private readonly string anonymousIdCookieName = "AnonymousId";
        public async Task<IActionResult> Index()
        {
            Basket? basket;

            if (User?.Identity?.IsAuthenticated == true)
            {
                var user = await userManager.GetUserAsync(User);
                basket = await basketStorage.TryGetByUserIdAsync(user!.Id);
            }

            else
            {
                string? anonymousId = HttpContext.Request.Cookies[anonymousIdCookieName];
                anonymousId ??= CorrelationIdGenerator.GetNextId(); // если пользователь впервые зашел, то куки нету, и мы ее создаем

                HttpContext.Response.Cookies.Append(anonymousIdCookieName, anonymousId);

                basket = await basketStorage.TryGetByAnonymousIdAsync(anonymousId);
            }

            if (basket == null || basket.PositionsInBasket.Count == 0)
                return View("EmptyBasket");

            return View("Basket", basket.ToBasketViewModel());
        }
        public async Task<IActionResult> AddBook(int bookId)
        {
            Book? book = await booksStorage.TryGetByIdAsync(bookId);

            if (book == null)
                return NotFound($"Книга с Id - \"{bookId}\" не найдена.");

            var basket = await GetOrCreateBasketAsync(); 
            await basketStorage.AddBookToBasketAsync(basket, book);
              
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> RemoveBook(int bookId)
        {
            Book? book = await booksStorage.TryGetByIdAsync(bookId);

            if (book == null)
                return NotFound($"Книга с Id - \"{bookId}\" не найдена.");

            var basket = await GetBasketAsync();
             
            if (basket == null)
                return NotFound("Корзина не найдена");

            await basketStorage.RemoveBookToBasketAsync(basket, book);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> ClearBasket(int basketId)
        {
            Basket? basket = await basketStorage.TryGetByIdAsync(basketId);
            if (basket == null)
                return NotFound($"Корзина с Id - \"{basketId}\" не найдена");

            await basketStorage.ClearByIdAsync(basketId);
            return RedirectToAction(nameof(Index));
        }
        private async Task<Basket> GetOrCreateBasketAsync()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var user = await userManager.GetUserAsync(User);
                Basket? basket = await basketStorage.TryGetByUserIdAsync(user!.Id);

                if (basket == null)
                {
                    basket = new()
                    {
                        UserId = user!.Id, 
                    };

                    await basketStorage.AddAsync(basket);
                } 
                return basket;
            }

            else
            {
                string? anonymousId = HttpContext.Request.Cookies[anonymousIdCookieName];
                anonymousId ??= CorrelationIdGenerator.GetNextId(); // если пользователь впервые зашел, то куки нету, и мы ее создаем

                HttpContext.Response.Cookies.Append(anonymousIdCookieName, anonymousId);

                var basket = await basketStorage.TryGetByAnonymousIdAsync(anonymousId);

                if (basket == null)
                {
                    basket = new()
                    {
                        AnonymousId = anonymousId, 
                    };

                    await basketStorage.AddAsync(basket);
                } 
                return basket;
            }
        }
        private async Task<Basket?> GetBasketAsync()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var user = await userManager.GetUserAsync(User);
                return await basketStorage.TryGetByUserIdAsync(user!.Id); 
            }

            else
            {
                string? anonymousId = HttpContext.Request.Cookies[anonymousIdCookieName];
                anonymousId ??= CorrelationIdGenerator.GetNextId(); // если пользователь впервые зашел, то куки нету, и мы ее создаем

                HttpContext.Response.Cookies.Append(anonymousIdCookieName, anonymousId);

                return await basketStorage.TryGetByAnonymousIdAsync(anonymousId); 
            }
        }
    }
}
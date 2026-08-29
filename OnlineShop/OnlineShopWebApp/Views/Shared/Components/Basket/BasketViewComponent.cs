using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Helpers;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.Views.Shared.Components.Basket
{
    public class BasketViewComponent(IBasketsStorage basketsStorage, UserManager<User> userManager) : ViewComponent
    { 
        private readonly IBasketsStorage basketsStorage = basketsStorage;
        private readonly UserManager<User> userManager = userManager;
        const string anonymousIdCookieName = "AnonymousId";
        public async Task<IViewComponentResult> InvokeAsync()
        {
            OnlineShop.Db.Models.Basket? basket;
            decimal booksCount = 0;
            if (User?.Identity?.IsAuthenticated == true)
            {
                var user = await userManager.GetUserAsync((System.Security.Claims.ClaimsPrincipal)User);

                basket = await basketsStorage.TryGetByUserIdAsync(user!.Id);
                booksCount = basket?.ToBasketViewModel()?.Quantity ?? 0;
            }

            else
            {
                string? anonymousId = HttpContext.Request.Cookies[anonymousIdCookieName];
                if(!string.IsNullOrEmpty(anonymousId))
                { 
                    basket = await basketsStorage.TryGetByAnonymousIdAsync(anonymousId);
                    booksCount = basket?.ToBasketViewModel()?.Quantity ?? 0;
                }
            } 

            return View("Basket", booksCount);
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShopWebApp.Views.Shared.Components.Favourite
{
    public class FavouriteViewComponent(IFavouriteStorage favouriteStorage, UserManager<User> userManager) : ViewComponent
    {
        private readonly IFavouriteStorage favouriteStorage = favouriteStorage;
        private readonly UserManager<User> userManager = userManager;
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await userManager.GetUserAsync((System.Security.Claims.ClaimsPrincipal)User);

            int userId = 0;

            if (user != null)
            {
                userId = user.Id;
            } 

            var favourite = await favouriteStorage.TryGetByUserIdAsync(userId);
            var booksCount = favourite?.Books.Count ?? 0;

            return View("Favourite", booksCount);
        }
    }
}
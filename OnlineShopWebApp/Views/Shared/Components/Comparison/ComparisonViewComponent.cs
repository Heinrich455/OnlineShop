using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShopWebApp.Views.Shared.Components.Comparison
{ 
    public class ComparisonViewComponent(IComparisonStorage comparisonStorage, UserManager<User> userManager) : ViewComponent
    {
        private readonly IComparisonStorage comparisonStorage = comparisonStorage;
        private readonly UserManager<User> userManager = userManager;
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await userManager.GetUserAsync((System.Security.Claims.ClaimsPrincipal)User);

            int userId = 0;

            if (user != null)
            {
                userId = user.Id;
            }

            var comparison = await comparisonStorage.TryGetByUserIdAsync(userId);
            var booksCount = comparison?.BooksId.Count ?? 0;

            return View("Comparison", booksCount);
        }
    }
}

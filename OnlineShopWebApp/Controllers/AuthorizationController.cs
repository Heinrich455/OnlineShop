using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.ViewModels;

namespace OnlineShopWebApp.Controllers
{
    public class AuthorizationController(SignInManager<User> signInManager, IBasketsStorage basketStorage) : Controller
    {
        private readonly SignInManager<User> signInManager = signInManager;
        private readonly IBasketsStorage basketStorage = basketStorage;
        private readonly string anonymousIdCookieName = "AnonymousId";
        public IActionResult Authorization(string? returnUrl)
        {
            return View(new AuthorizationViewModel() { ReturnUrl = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> Authorization(AuthorizationViewModel authorization)
        {
            if (!ModelState.IsValid)
                return View(authorization);

            var result = await signInManager.PasswordSignInAsync(
                authorization.Login, authorization.Password, authorization.RememberMe, false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Не верный логин или пароль");
                return View(authorization);
            }

            string? anonymousId = HttpContext.Request.Cookies[anonymousIdCookieName]; 
            var user = await signInManager.UserManager.FindByEmailAsync(authorization.Login);

            if (!string.IsNullOrEmpty(anonymousId) && user != null)
            {
                var anonymousBasket = await basketStorage.TryGetByAnonymousIdAsync(anonymousId); 
                var basket = await basketStorage.TryGetByUserIdAsync(user.Id);

                if (anonymousBasket != null)
                {
                    if (basket == null)
                    {
                        anonymousBasket.UserId = user.Id;
                        await basketStorage.SaveChangesAsync(anonymousBasket);
                    }

                    else
                    {
                        await basketStorage.TransferPositionsFromAnonymousBasketToAuthorizedUserBasketAsync(anonymousBasket, basket);
                        //await basketStorage.DeleteByIdAsync(anonymousBasket.Id);
                    }
                }
                  
                HttpContext.Response.Cookies.Delete(anonymousIdCookieName);
            }

            if (authorization.ReturnUrl == null)
                return RedirectToAction("Index", "User");

            return Redirect(authorization.ReturnUrl);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
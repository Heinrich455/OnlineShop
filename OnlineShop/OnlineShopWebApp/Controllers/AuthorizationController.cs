using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.ViewModels;

namespace OnlineShopWebApp.Controllers
{
    public class AuthorizationController(SignInManager<User> signInManager) : Controller
    {
        private readonly SignInManager<User> signInManager = signInManager;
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
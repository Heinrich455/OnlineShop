using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.ViewModels;

namespace OnlineShopWebApp.Controllers
{
    public class RegistrationController(UserManager<User> userManager, SignInManager<User> signInManager, IBasketsStorage basketStorage) : Controller
    {
        private readonly UserManager<User> userManager = userManager;
        private readonly SignInManager<User> signInManager = signInManager;
        private readonly IBasketsStorage basketStorage = basketStorage;
        private readonly string anonymousIdCookieName = "AnonymousId";
        public IActionResult Registration(string? returnUrl)
        {
            return View(new RegistrationViewModel() { ReturnUrl = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> Registration(RegistrationViewModel registration)
        {
            if (!ModelState.IsValid)
                return View(registration);

            var checkEmail = await userManager.FindByEmailAsync(registration.Login);

            if (checkEmail != null)
            {
                ModelState.AddModelError(string.Empty, "Такой пользователь уже сущесвует");
                return View(registration);
            }

            if (registration.Login == registration.Password)
            { 
                ModelState.AddModelError(string.Empty, "Имя и пароль не должны совпадать"); 
                return View(registration); 
            }
             
            User user = new()
            {
                UserName = registration.Login,
                Email = registration.Login,
                DateOfRegistration = DateTime.Now 
            };
             
            await userManager.CreateAsync(user, registration.Password); 
            await signInManager.SignInAsync(user, true);

            string? anonymousId = HttpContext.Request.Cookies[anonymousIdCookieName];

            if (!string.IsNullOrEmpty(anonymousId))
            {
                var anonymousBasket = await basketStorage.TryGetByAnonymousIdAsync(anonymousId);
                 
                if (anonymousBasket == null)
                    return NotFound("Корзина не найдена");
                 
                var basket = await basketStorage.TryGetByUserIdAsync(user.Id);

                if(basket == null)
                { 
                    anonymousBasket.UserId = user.Id;
                    await basketStorage.SaveChangesAsync(anonymousBasket);
                }

               /* else
                { 
                    await basketStorage.TransferPositionsFromAnonymousBasketToAuthorizedUserBasketAsync(anonymousBasket, basket);
                    await basketStorage.DeleteByIdAsync(anonymousBasket.Id);
                }*/
                  
                HttpContext.Response.Cookies.Delete(anonymousIdCookieName);
            }
             
            if (registration.ReturnUrl == null)
                return RedirectToAction("Index", "User");

            return Redirect(registration.ReturnUrl);
        }
    }
}
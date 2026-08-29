using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Enums;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.ViewModels;

namespace OnlineShopWebApp.Controllers
{
    [Authorize]
    public class OrderController(IBasketsStorage basketStorage, IOrdersStorage ordersStorage, UserManager<User> userManager) : Controller
    {
        private readonly IBasketsStorage basketStorage = basketStorage;
        private readonly IOrdersStorage ordersStorage = ordersStorage;
        private readonly UserManager<User> userManager = userManager;

        [HttpPost]
        public async Task <IActionResult> Create(DeliveryInfoViewModel deliveryInfoViewModel)
        {
            if (!ModelState.IsValid)
                return View("Views/Shared/Components/Order/Order.cshtml", deliveryInfoViewModel);

            var user = await userManager.GetUserAsync(User);
            int userId = user!.Id;
            string userLogin = user.Email!;

            var basket = await basketStorage.TryGetByIdAsync(deliveryInfoViewModel.BasketId);

            if (basket == null)
                return NotFound("Корзина не найдена");

            Order order = new()
            { 
                UserId = userId,
                UserLogin = userLogin,
                UserName = deliveryInfoViewModel.Name,
                Address = deliveryInfoViewModel.Address,
                Phone = deliveryInfoViewModel.Phone,
                Price = basket.ToBasketViewModel().TotalPrice,
                DateTime = DateTime.Now,
                Status = Status.created,
                OrderItems = basket.PositionsInBasket.ToOrderItems()
            };

            await ordersStorage.AddAsync(order);
            await basketStorage.ClearByIdAsync(deliveryInfoViewModel.BasketId);

            return RedirectToAction("Index", "User");
        }
    }
}
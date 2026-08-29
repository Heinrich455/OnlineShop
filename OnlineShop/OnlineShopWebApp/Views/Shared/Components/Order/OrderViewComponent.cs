using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.ViewModels;

namespace OnlineShopWebApp.Views.Shared.Components.Order
{
    public class OrderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int basketId) 
        {
            var model = new DeliveryInfoViewModel
            {
                BasketId = basketId
            };
            return View("Order", model);
        }
    }
}
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.ViewModels
{
    public class BasketViewModel
    {
        public List<PositionInBasket> PositionsInBasket { get; set; } = [];
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal TotalPrice => PositionsInBasket.Sum(position => position.ToPositionInBasketViewModel().PriceForTheEntireQuantity);
        public decimal Quantity => PositionsInBasket.Sum(book => book.Quantity);
        public BasketViewModel() { }
    }
}
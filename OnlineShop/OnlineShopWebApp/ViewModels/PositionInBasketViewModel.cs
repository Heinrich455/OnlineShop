using OnlineShop.Db.Models;

namespace OnlineShopWebApp.ViewModels
{
    public class PositionInBasketViewModel
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int BasketId { get; set; }
        public Book Book { get; set; } = new Book();
        public Basket Basket { get; set; } = new Basket();
        public int Quantity { get; set; }
        public decimal Price => Book.Cost;
        public decimal PriceForTheEntireQuantity => Price * Quantity; 
    }
}
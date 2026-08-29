namespace OnlineShopWebApp.ViewModels
{
    public class OrderItemViewModel
    {
        public int Id { get; set; }
        public string BookName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal PriceForTheEntireQuantity => Price * Quantity;
    }
}

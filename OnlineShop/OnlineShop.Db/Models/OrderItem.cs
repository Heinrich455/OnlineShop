namespace OnlineShop.Db.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public string BookName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public Order Order { get; set; } = new();
        public OrderItem() { }
    }
}

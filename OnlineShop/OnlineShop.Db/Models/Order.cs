using OnlineShop.Db.Enums;
using OnlineShop.Db.Helpers;

namespace OnlineShop.Db.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; } 
        public string UserLogin { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public List<OrderItem> OrderItems { get; set; } = [];
        public DateTime DateTime { get; set; } = new();
        public Status Status { get; set; } = new();
        public Order() { }
    }
}
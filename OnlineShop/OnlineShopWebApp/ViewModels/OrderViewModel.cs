using OnlineShop.Db.Enums;

namespace OnlineShopWebApp.ViewModels
{
    public class OrderViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserLogin { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public List<OrderItemViewModel> OrderItemViewModels { get; set; } = [];
        public int TotalQuantity => OrderItemViewModels.Sum(or => or.Quantity);
        public DateTime DateTime { get; set; } 
        public Status Status { get; set; }
    }
}
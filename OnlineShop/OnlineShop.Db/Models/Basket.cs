namespace OnlineShop.Db.Models
{
    public class Basket
    {
        public int Id { get; set; } 
        public int UserId { get; set; } 
        public string? AnonymousId { get; set; }
        public List<PositionInBasket> PositionsInBasket { get; set; } = [];
        public DateTime LastModifiedDateTime { get; set; } = new(); 
        public Basket() {}
    }
}
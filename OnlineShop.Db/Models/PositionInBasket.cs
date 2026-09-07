namespace OnlineShop.Db.Models
{
    public class PositionInBasket
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int BasketId { get; set; }
        public Book Book { get; set; } = null!;
        public Basket Basket { get; set; } = null!;
        public int Quantity { get; set; }
        public PositionInBasket() { }
    }
}
namespace OnlineShop.Db.Models
{
    public class UserFavourite
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public List<Book> Books { get; set; } = [];
        public UserFavourite() { }
    }
}
namespace OnlineShop.Db.Models
{
    public class UserComparison
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public List<int> BooksId { get; set; } = [];
        public UserComparison() { }
    }
}
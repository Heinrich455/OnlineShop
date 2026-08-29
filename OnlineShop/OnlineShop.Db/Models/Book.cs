using OnlineShop.Db.Enums;

namespace OnlineShop.Db.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int NumberOfPages { get; set; } 
        public decimal Cost { get; set; } 
        public string? Description { get; set; } 
        public Genres Genre { get; set; }  
        public CoverType Cover { get; set; }  
        public string PhotoPath { get; set; } = "/img/noPicture.png";
        public List<UserFavourite> UserFavourites { get; set; } = [];
        public List<PositionInBasket> PositionInBaskets { get; set; } = [];
        public Book() { }
    }
}
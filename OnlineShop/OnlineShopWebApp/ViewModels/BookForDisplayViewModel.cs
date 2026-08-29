using OnlineShop.Db.Enums;

namespace OnlineShopWebApp.ViewModels
{
    public class BookForDisplayViewModel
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
    }
}

using OnlineShop.Db.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Не указано название")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Название может быть от {2} до {1} символов")]
        [DataType(DataType.Text)]
        public string Name { get; set; } = "";

        [DataType(DataType.Text)]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Автор может быть указан от {2} до {1} символов")]
        public string? Author { get; set; }
        public int? NumberOfPages { get; set; } = 1; // отдельная валидация в контроллере
        public decimal? Cost { get; set; } // отдельная валидация в контроллере

        [DataType(DataType.Text)]
        [StringLength(4096, ErrorMessage = "Описание может быть до 4096 символов")]
        public string? Description { get; set; }
        public Genres? Genre { get; set; }
        public CoverType? Cover { get; set; }
    }
}
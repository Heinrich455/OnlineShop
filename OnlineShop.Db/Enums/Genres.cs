using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Db.Enums
{
    public enum Genres
    {
        [Display(Name = "Не указан")]
        unknown = 0,

        [Display(Name = "Роман")]
        novel = 1,

        [Display(Name = "Новелла")]
        novella = 2,

        [Display(Name = "Комедия")]
        comedy = 3,

        [Display(Name = "Трагедия")]
        tragedy = 4,

        [Display(Name = "Фантастика")]
        fantasy = 5,

        [Display(Name = "Поезия")]
        poetry = 6,

        [Display(Name = "Детектив")]
        detective = 7,

        [Display(Name = "Драма")]
        drama = 8,

        [Display(Name = "Лирика")]
        lyrics = 9,

        [Display(Name = "Триллер ")]
        thriller = 10
    }
}
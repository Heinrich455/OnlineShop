using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Db.Enums
{
    public enum Status
    {
        [Display(Name = "Не указан")]
        unknown = 0,

        [Display(Name = "Создан")]
        created = 1,

        [Display(Name = "Обработан")]
        processed = 2,

        [Display(Name = "В пути")]
        on_the_way = 3,

        [Display(Name = "Доставлен")]
        delivered = 4,

        [Display(Name = "Отменен")]
        cancelled = 5
    }
}
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Db.Enums
{
    public enum CoverType
    {
        [Display(Name = "Не указан")]
        unknown = 0,

        [Display(Name = "Твердый переплет № 7")]
        hardcover_binding_No_7 = 1,

        [Display(Name = "Твердый переплет № 7Б")]
        hardcover_binding_No_7B = 2,

        [Display(Name = "Твердый переплет № 7БЦ")]
        hardcover_binding_No_7BС = 3,

        [Display(Name = "Твердый французский переплет")]
        hardcover_frenchBinding = 4,

        [Display(Name = "Твердый канальный переплет")]
        hardcover_channelBinding = 5,

        [Display(Name = "Твердый цельнокожаный переплет")]
        hardcover_FullLeatherBinding = 6,

        [Display(Name = "Твердый полукожаный переплет")]
        hardcover_HalfLeatherBinding = 7,

        [Display(Name = "Мягкий интегральный переплет")]
        softcover_integralBinding = 8,

        [Display(Name = "Мягкий пружинный переплет")]
        softcover_springBinding = 9,

        [Display(Name = "Мягкий переплет скобой")]
        softcover_stableBinding = 10,

        [Display(Name = "Термопереплет")]
        thermalBinding = 11
    }
}
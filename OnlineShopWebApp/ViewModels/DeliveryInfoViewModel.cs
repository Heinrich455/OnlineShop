using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.ViewModels
{
    public class DeliveryInfoViewModel
    {
        [Required(ErrorMessage = "Не указано имя")]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Имя должно быть от {2} до {1} символов")]
        [DataType(DataType.Text)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Не указан адрес доставки")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Адрес должен быть от {2} до {1} символов")]
        [DataType(DataType.Text)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Не указан ваш телефон")]
        [DataType(DataType.PhoneNumber)]
        [Phone(ErrorMessage = "Телефон может содержать только цифры")]
        [StringLength(16, MinimumLength = 5, ErrorMessage = "Телефон должен быть от {2} до {1} символов")]
        public string Phone { get; set; } = string.Empty;
        public int BasketId { get; set; }
    }
}
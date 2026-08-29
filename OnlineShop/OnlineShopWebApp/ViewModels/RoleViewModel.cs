using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.ViewModels
{
    public class RoleViewModel
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "Не указано название роли")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Название роли может быть от {2} до {1} символов")]
        [DataType(DataType.Text)]
        public string Name { get; set; } = "Guest"; 
        public RoleViewModel() { }
    }
}

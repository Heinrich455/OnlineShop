using OnlineShop.Db.Models;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace OnlineShopWebApp.ViewModels
{
    public class UserViewModel
    {
        public User User { get; set; } = new();
        public List<Role> Roles { get; set; } = [];
        public string? RoleName { get; set; }
        public int RoleId { get; set; }

        [StringLength(25, MinimumLength = 2, ErrorMessage = "Имя должно быть от {2} до {1} символов")]
        [DataType(DataType.Text)]
        public string? Name { get; set; }

        [StringLength(100, MinimumLength = 5, ErrorMessage = "Адрес должен быть от {2} до {1} символов")]
        [DataType(DataType.Text)]
        public string? Address { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Phone(ErrorMessage = "Телефон может содержать только цифры")]
        [StringLength(16, MinimumLength = 5, ErrorMessage = "Телефон должен быть от {2} до {1} символов")]
        public string? Phone { get; set; }

        [StringLength(50, MinimumLength = 6, ErrorMessage = "Пароль должен быть от {2} до {1} символов")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }
        public UserViewModel(User user, string? roleName, int roleId, List<Role> roles)
        {
            User = user;
            RoleName = roleName; 
            Roles = roles;
            RoleId = roleId;
            Name = user.Name;
            Address = user.Address;
            Phone = user.PhoneNumber;
        }
        public UserViewModel() { }
    }
}

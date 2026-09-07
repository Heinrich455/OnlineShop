using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.ViewModels;
using OnlineShop.Db.Helpers;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController(UserManager<User> userManager, RoleManager<Role> roleManager) : Controller
    { 
        private readonly UserManager<User> userManager  = userManager;
        private readonly RoleManager<Role> roleManager = roleManager;

        [HttpPost]
        public async Task<IActionResult> Create(RegistrationViewModel registration)
        {
            if (this.ModelStateIsNotValid() is { } error) // конструкция x is { } y - Проверяет, что x не null - { },
                                                          // и если да — присваивает его значение переменной y.
                return error;
             
            var checkEmail = await userManager.FindByEmailAsync(registration.Login);
            if (checkEmail != null)
            {
                ModelState.AddModelError(string.Empty, "Такой пользователь уже сущесвует");
                return View(registration);
            }

            if (registration.Login == registration.Password)
            {
                ModelState.AddModelError(string.Empty, "Имя и пароль не должны совпадать");
                return View(registration);
            } 

            User user = new()
            {
                UserName = registration.Login,
                Email = registration.Login,
                DateOfRegistration = DateTime.Now
            };

            await userManager.CreateAsync(user, registration.Password); 

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task <IActionResult> DeleteUserById(int userId)
        { 
            var userExists = await userManager.FindByIdAsync(userId);
            if (userExists == null)
                return Json(new { success = false, message = "Пользователь не найден." });

            var user = await userManager.GetUserAsync(User);
              
            if (user!.Id == userId)
                return Json(new { success = false, message = "Нельзя удалять самого себя." });

            await userManager.DeleteAsync(userExists); 
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> ChangeUserRole(int userId, int roleId)
        {
            var userExists = await userManager.FindByIdAsync(userId);
            if (userExists == null)
                return Json(new { success = false, message = "Пользователь не найден." });

            var roleExists = await roleManager.FindByIdAsync(roleId);
            if (string.IsNullOrEmpty(roleExists?.Name))
                return Json(new { success = false, message = "Роль не найдена." });

            var deleteRole = await userManager.GetRolesAsync(userExists);

            await userManager.AddToRoleAsync(userExists, roleExists.Name);
            await userManager.RemoveFromRoleAsync(userExists, deleteRole.First());

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> EditInformation(UserViewModel userViewModel)
        {
            var userExists = await userManager.FindByIdAsync(userViewModel.User.Id);
            if (userExists == null)
                return Json(new { success = false, message = "Пользователь не найден." });

            if (this.ModelStateIsNotValid() is { } error) // конструкция x is { } y - Проверяет, что x не null - { },
                                                          // и если да — присваивает его значение переменной y.
                return error;

            if (!string.IsNullOrWhiteSpace(userViewModel.Name))
                userExists.Name = userViewModel.Name;

            if (!string.IsNullOrWhiteSpace(userViewModel.Phone))
                userExists.PhoneNumber = userViewModel.Phone;

            if (!string.IsNullOrWhiteSpace(userViewModel.Address))
                userExists.Address = userViewModel.Address;

            await userManager.UpdateAsync(userExists);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> EditPassword(UserViewModel userViewModel)
        {
            var userExists = await userManager.FindByIdAsync(userViewModel.User.Id);
            if (userExists == null)
                return Json(new { success = false, message = "Пользователь не найден." });

            if (this.ModelStateIsNotValid() is { } error) // конструкция x is { } y - Проверяет, что x не null - { },
                                                          // и если да — присваивает его значение переменной y.
                return error;

            if (!string.IsNullOrWhiteSpace(userViewModel.Password))
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(userExists);
                var result = await userManager.ResetPasswordAsync(userExists, token, userViewModel.Password);
               
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToArray();
                    return Json(new { success = false, errors });
                }

                return Json(new { success = false });
            }

            return Json(new { success = true });
        }
    }
} 
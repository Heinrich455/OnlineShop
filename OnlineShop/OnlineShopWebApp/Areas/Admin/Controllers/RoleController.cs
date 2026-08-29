using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.ViewModels;

namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RoleController(RoleManager<Role> roleManager) : Controller
    {
        private readonly RoleManager<Role> roleManager = roleManager;

        [HttpPost]
        public async Task<IActionResult> Create(RoleViewModel roleViewModel)
        {
            if (await roleManager.RoleExistsAsync(roleViewModel.Name.Trim()))
                ModelState.AddModelError("Name", "Роль с таким названием уже существует!");
             
            if (this.ModelStateIsNotValid() is { } error) // конструкция x is { } y - Проверяет, что x не null - { }, и если да — присваивает его значение переменной y.
                return error;

            await roleManager.CreateAsync(roleViewModel.ToRole());
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteById(string roleId)
        {
            var role = await roleManager.FindByIdAsync(roleId);

            if (role == null)
                return Json(new { success = false, message = "Роль не найдена." });

            await roleManager.DeleteAsync(role);
            return Json(new { success = true });
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Enums;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.ViewModels;

namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController(IBooksStorage booksStorage, IOrdersStorage ordersStorage, UserManager<User> userManager, RoleManager<Role> roleManager) : Controller
    {
        private readonly IBooksStorage booksStorage = booksStorage;
        private readonly IOrdersStorage ordersStorage = ordersStorage;  
        private readonly UserManager<User> userManager = userManager;
        private readonly RoleManager<Role> roleManager = roleManager;
        public async Task<IActionResult> ShowOrders()
        {
            var orders = await ordersStorage.GetAllAsync();
            return View(orders.ToOrderViewModels());
        }
        public async Task<IActionResult> ShowUsers()
        {
            var users = await userManager.Users.ToListAsync(); 
            var roles = await roleManager.Roles.ToListAsync();

            List<UserViewModel> usersViewModel = [];

            foreach (var user in users)
            {
                var roleNames = await userManager.GetRolesAsync(user);
                var roleName = roleNames.First();

                var role = await roleManager.FindByNameAsync(roleName);
                var roleId = role!.Id;

                UserViewModel userViewModel = new(user, roleName, roleId, roles);
                usersViewModel.Add(userViewModel);
            }

            return View(usersViewModel);
        }
        public async Task<IActionResult> ShowRoles()
        {
            var roles = await roleManager.Roles.ToListAsync();
            return View(roles.ToRoleViewModels());
        }
        public async Task <IActionResult> ShowProducts()
        {
            var books = await booksStorage.GetAllAsync();
            return View(books.ToAdminProductsViewModel());
        }
        public async Task<IActionResult> ChangeStatusOrder(int orderId, Status newStatus)
        {
            var order = await ordersStorage.TryGetByIdAsync(orderId);
            if (order == null) return Json(new
            {
                success = false,
                message = "OrderNotFound"
            });

            order.Status = newStatus;
            await ordersStorage.SaveChangesAsync(order);

            return Json(new
            {
                success = true,
                newStatusName = newStatus.GetDisplayName(),
                newStatusValue = (int)newStatus,
                newStatusClass = StatusButtonClass.GetStatusButtonClass(newStatus)
            });
        }
    }
}
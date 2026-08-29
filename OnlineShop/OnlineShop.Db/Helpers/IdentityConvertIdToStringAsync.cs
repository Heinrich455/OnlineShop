using Microsoft.AspNetCore.Identity;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Helpers
{
    public static class IdentityConvertIdToStringAsync
    { 
        public static async Task<User?> FindByIdAsync(this UserManager<User> userManager, int id)
        {
            return await userManager.FindByIdAsync(id.ToString());
        }
        public static async Task<Role?> FindByIdAsync(this RoleManager<Role> roleManager, int id)
        {
            return await roleManager.FindByIdAsync(id.ToString());
        }
    }
}

using Microsoft.AspNetCore.Identity;
using OnlineShop.Db.Models;

namespace OnlineShop.Db
{
    public class IdentityInitializer
    {
        public static async Task Initialize(UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            var adminEmail = "admin@mail.ru";
            var password = "Admin@mail.ru1!";

            if (await roleManager.FindByNameAsync("Admin") == null)
                await roleManager.CreateAsync(new Role("Admin"));

            if (await roleManager.FindByNameAsync("User") == null)
                await roleManager.CreateAsync(new Role("User"));

            if (await userManager.FindByNameAsync(adminEmail) == null)
            {
                var admin = new User { Email = adminEmail, UserName = adminEmail };
                var result = await userManager.CreateAsync(admin, password);

                if (result.Succeeded) 
                    await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
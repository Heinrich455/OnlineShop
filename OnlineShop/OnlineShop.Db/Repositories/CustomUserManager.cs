using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Repositories
{
    public class CustomUserManager(IUserStore<User> userStore, IOptions<IdentityOptions> options, IPasswordHasher<User> passwordHasher,
        IEnumerable<IUserValidator<User>> userValidators, IEnumerable<IPasswordValidator<User>> passwordValidators, ILookupNormalizer lookupNormalizer,
        IdentityErrorDescriber identityErrorDescriber, IServiceProvider serviceProvider, ILogger<UserManager<User>> logger, IBasketsStorage basketsStorage,
        IFavouriteStorage favouriteStorage, IComparisonStorage comparisonStorage, RoleManager<Role> roleManager) : UserManager<User>
        (userStore, options, passwordHasher, userValidators, passwordValidators, lookupNormalizer, identityErrorDescriber, serviceProvider, logger)
    {
        private readonly IBasketsStorage basketsStorage = basketsStorage;
        private readonly IFavouriteStorage favouriteStorage = favouriteStorage;
        private readonly IComparisonStorage comparisonStorage = comparisonStorage;
        private readonly RoleManager<Role> roleManager = roleManager;
        public override async Task<IdentityResult> DeleteAsync(User user)
        {
            await basketsStorage.DeleteByUserIdAsync(user.Id);
            await favouriteStorage.DeleteByUserIdAsync(user.Id);
            await comparisonStorage.DeleteByUserIdAsync(user.Id);

            return await base.DeleteAsync(user);
        }
        public override async Task<IdentityResult> CreateAsync(User user)
        {
            if (await roleManager.FindByNameAsync("User") == null)
                await roleManager.CreateAsync(new Role("User"));
           
            await base.CreateAsync(user);
            return await AddToRoleAsync(user, "User");
        }
    }
}

using Microsoft.AspNetCore.Identity;

namespace OnlineShop.Db.Models
{
    public class Role : IdentityRole<int>
    {
        public Role() { }

        public Role(string roleName) : base(roleName)
        {
            
        }
    }
}

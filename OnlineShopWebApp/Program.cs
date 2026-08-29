using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShop.Db.Repositories;
using Serilog;
using System.Globalization;

namespace OnlineShopWebApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[]
                {
                    new CultureInfo("en-US")
                };
                options.DefaultRequestCulture = new RequestCulture("en-US");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });
             
            builder.Services.AddDbContext<DatabaseContext>(options => 
                options.UseSqlServer(builder.Configuration.GetConnectionString("Online_shop")));

            builder.Services.AddDbContext<IdentityContext>(options => 
               options.UseSqlServer(builder.Configuration.GetConnectionString("Online_shop")));
             
            builder.Services.AddIdentity<User, Role>().AddUserManager<CustomUserManager>().AddEntityFrameworkStores<IdentityContext>().AddDefaultTokenProviders();
             
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromDays(1);
                options.LoginPath = "/Authorization/Authorization";
                options.LogoutPath = "/Authorization/LogoutPath";
                options.Cookie = new() { IsEssential = true };
            });

            builder.Services.AddTransient<IBooksStorage, BooksDbRepository>();
            builder.Services.AddTransient<IFavouriteStorage, FavouritesDbRepository>();
            builder.Services.AddTransient<IBasketsStorage, BasketsDbRepository>();
            builder.Services.AddTransient<IOrdersStorage, OrdersDbRepository>();
            builder.Services.AddTransient<IComparisonStorage, ComparisonsDbRepository>();

            Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).CreateLogger();

            builder.Host.UseSerilog();
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
                db.Database.Migrate();

                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
                var userManager = scope.ServiceProvider.GetRequiredService<CustomUserManager>();
                await IdentityInitializer.Initialize(userManager, roleManager);
            }

            app.UseSerilogRequestLogging();
            app.UseRequestLocalization();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.MapStaticAssets();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "MyArea",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}

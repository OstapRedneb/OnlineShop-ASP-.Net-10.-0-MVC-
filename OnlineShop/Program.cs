using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Services;
using OnlineShop.Services.Interfaces;
using OnlineShop.Services.JsonServices;
using Serilog;
using OnlineShop.Db;

namespace OnlineShop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Host.UseSerilog
                (
                    (context, configuration) =>
                        configuration.ReadFrom
                        .Configuration(context.Configuration)
                        .Enrich.WithProperty("ApplicationName", "Cyber Shop")
                );

            builder.Services.AddSingleton<DatabaseContext>();
            builder.Services.AddScoped<IProductService, ProductServiceDb>();
            builder.Services.AddScoped<ICartService, CartServiceDb>();
            builder.Services.AddScoped<IFavoriteService,  FavoriteService>();
            builder.Services.AddScoped<IOrderListService, OrderListService>();
            builder.Services.AddScoped<IComparatorService, ComparatorService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IRoleService, RoleService>();

            var app = builder.Build();

            app.UseSerilogRequestLogging();

            app.UseHttpsRedirection();
            app.UseRouting();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Initial}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Initial}/{id?}");

            app.Run();
        }
    }
}

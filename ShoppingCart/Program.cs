using Microsoft.EntityFrameworkCore;
using ShoppingCart.Data;

public class Program
{ 
    public static void Main(string[] args)
    { 
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddDbContext<ShoppingCartDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShoppingCartDbContext>();
            if (args.Contains("--reset-db"))
                db.Database.EnsureDeleted();
            db.Database.Migrate();
        }

        app.MapControllers();
        app.Run();
    }
}
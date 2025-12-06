using Caching.Services;
using DistributedCache.Data;
using Microsoft.EntityFrameworkCore;

namespace DistributedCache
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Default Connection

            //install pakage: Microsoft.Extensions.Caching.StackExchangeRedis
            //
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = builder.Configuration.GetConnectionString("Redis");
                options.InstanceName = "DistributedCache";
            });


            #endregion

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddControllers();
            builder.Services.AddScoped<IProductService, ProductService>();
            var app = builder.Build();
            #region Update Migration
            var scope = app.Services.CreateScope();
            var dbContext=scope.ServiceProvider.GetService<AppDbContext>();
            await dbContext.Database.MigrateAsync();


            #endregion
            app.MapControllers();

            app.Run();
        }
    }
}

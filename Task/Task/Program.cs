using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TaskRepository.Data;
using TaskRepository.Entities;
using TaskRepository.Repositories.Implementations;
using TaskRepository.Repositories.Interfaces;
using TaskServices.Services.Implementations;
using TaskServices.Services.Interfaces;

namespace TaskAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddDbContext<TaskContext>(options => options.UseInMemoryDatabase("InMemoryDatabase"));
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductService, ProductService>();

            // The websites that may call this API from a browser are listed in appsettings.json.
            var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];
            builder.Services.AddCors(options =>
                options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

            var app = builder.Build();

            app.UseCors();

            app.MapControllerRoute(name: "default", pattern: "{controller=Product}/{action=GetProducts}");

            SeedData(app.Services);

            app.Run();
        }

        /// <summary>Fills the in-memory database with the products from data.json.</summary>
        private static void SeedData(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskContext>();

            if (context.Products.Any())
            {
                return;
            }

            var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "data.json"));
            context.Products.AddRange(JsonSerializer.Deserialize<List<Product>>(json) ?? []);
            context.SaveChanges();
        }
    }
}

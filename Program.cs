using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MyApi.Data;
using MyApi.Models;
using MyApi.Repositories.Interfaces;
using MyApi.Repositories.Implementations;
using MyApi.Services.Interfaces;
using MyApi.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// ================= Controllers =================
builder.Services.AddControllers();

// ================= DB Context =================
builder.Services.AddDbContext<ApplicationContextDB>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ================= Dependency Injection (DI) =================
// Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

// Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISalesService, SalesService>();

// ================= Swagger =================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "POS (Point of Sale) API",
        Version = "v1",
        Description = "ASP.NET Core Web API لتعليم هندسة البرمجيات النظيفة (Clean Architecture)"
    });
});

var app = builder.Build();

// ================= Middleware =================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "POS API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// ================= Seed Database =================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationContextDB>();
        // إنشاء قاعدة البيانات والجداول تلقائياً في حال عدم وجودها
        context.Database.EnsureCreated();

        // بذر منتجات أولية تجريبية إذا كانت قاعدة البيانات فارغة
        if (!context.Products.Any())
        {
            context.Products.AddRange(
                new Product { Name = "شاشة كمبيوتر 24 بوصة", Price = 450.00m, Stock = 15 },
                new Product { Name = "ماوس لاسلكي", Price = 45.50m, Stock = 50 },
                new Product { Name = "لوحة مفاتيح ميكانيكية", Price = 120.00m, Stock = 25 },
                new Product { Name = "سماعة رأس لاسلكية", Price = 180.00m, Stock = 30 }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "حدث خطأ أثناء تهيئة قاعدة البيانات وبذر البيانات.");
    }
}

app.Run();
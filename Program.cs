using Microsoft.EntityFrameworkCore;
using ActiveRecordDemo.Data;
using ActiveRecordDemo.Models;

var builder = WebApplication.CreateBuilder(args);

// InMemory veritabanı (demo için — gerçek projede SQL Server kullanılır)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ActiveRecordDemoDB"));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Active Record Base'i yapılandır
ActiveRecordBase<Product>.Configure(app.Services);
ActiveRecordBase<Category>.Configure(app.Services);

// Seed verileri oluştur
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

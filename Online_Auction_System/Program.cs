using Microsoft.EntityFrameworkCore;
using Online_Auction_System.Models.DatabaseConnext;

var builder = WebApplication.CreateBuilder(args);

// ? ??ng ký DbContext TR??C khi Build()
builder.Services.AddDbContext<DatabaseConnextOnline>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DatabaseOnline")));

// Thêm MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ? C?u hình pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

using Microsoft.EntityFrameworkCore;
using Store.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Store")));
var app = builder.Build();
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Products}/{action=Index}/{id?}");
app.Run();

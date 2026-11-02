using Microsoft.EntityFrameworkCore;
using MVC_Campus_Lost_Found.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// I connect my DbContext to SQL Server using the connection string in appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// When the app starts, I create the database if it is not there and apply my migrations.
// This is what makes it work on another computer without any commands.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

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
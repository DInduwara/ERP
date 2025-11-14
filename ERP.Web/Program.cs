using ERP.Web.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics; // only needed if you uncomment the warnings line

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// EF Core (SQL Server) — config from appsettings.json or env var
//   Environment override: ConnectionStrings__DefaultConnection
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

    // Optional: log (don't throw) if EF thinks the model is changing each build.
    // Uncomment if you ever need it:
    // options.ConfigureWarnings(w => w.Log(RelationalEventId.PendingModelChangesWarning));
});

var app = builder.Build();

// Auto-migrate in Development or when AUTO_MIGRATE=true (useful in Docker)
using (var scope = app.Services.CreateScope())
{
    var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
    var db  = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var autoMigrate = Environment.GetEnvironmentVariable("AUTO_MIGRATE");

    if (env.IsDevelopment() || string.Equals(autoMigrate, "true", StringComparison.OrdinalIgnoreCase))
    {
        db.Database.Migrate();
    }
}

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

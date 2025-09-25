using Microsoft.EntityFrameworkCore;
using TandTFuel.Data;
using Microsoft.Data.SqlClient; // For SqlException

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// ✅ Add your ApplicationDbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ✅ Try DB connection/test on startup
try
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Try connecting to the database
    if (!dbContext.Database.CanConnect())
    {
        Console.WriteLine("❌ Cannot connect to the database. Please check the connection string or SQL Server.");
    }
    else
    {
        Console.WriteLine("✅ Database connection successful.");
    }
}
catch (SqlException ex)
{
    Console.WriteLine("❌ SQL Error while connecting to the database:");
    Console.WriteLine(ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("❌ Unexpected error during database setup:");
    Console.WriteLine(ex.Message);
}

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts(); // Adds HSTS in production
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();
app.Run();

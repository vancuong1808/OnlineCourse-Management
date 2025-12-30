using Microsoft.EntityFrameworkCore;
using OnlineCourseManagement.Data;
using DotNetEnv;

namespace OnlineCourseManagement;

public class Program
{ 
    public static void Main(string[] args)
    {
        Env.Load();
        var builder = WebApplication.CreateBuilder(args);
            
        // Add services to the container.
        builder.Services.AddControllersWithViews();

        var connectionString =
            builder.Configuration.GetConnectionString("MySqlConnection");

        builder.Services.AddDbContext<MyDbContext>(
            options => options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            )
        );

        builder.Services.AddAuthentication("OnlineCourseManagementAuthCookie")
            .AddCookie("OnlineCourseManagementAuthCookie", 
                options => {
                    options.LoginPath = "/Auth/Login";
                    options.AccessDeniedPath = "/Auth/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                });

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Admin", policy => policy.RequireRole("Admin"))
            .AddPolicy("User", policy => policy.RequireRole("User"));

        var app = builder.Build();

        try
        {
            SeedData.InitializeAsync(app).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing database: {ex.Message}");
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
        }

        app.UseStaticFiles();
        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}

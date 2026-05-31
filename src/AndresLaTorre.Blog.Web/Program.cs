using AndresLaTorre.Blog.Web.Data;
using AndresLaTorre.Blog.Web.Models;
using AndresLaTorre.Blog.Web.Middleware;
using AndresLaTorre.Blog.Web.Repositories;
using AndresLaTorre.Blog.Web.Repositories.Interfaces;
using AndresLaTorre.Blog.Web.Services;
using AndresLaTorre.Blog.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AndresLaTorre.Blog.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
        });

        builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        builder.Services.AddScoped<IPostRepository, PostRepository>();
        builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
        builder.Services.AddScoped<ILikeRepository, LikeRepository>();

        builder.Services.AddScoped<IPostService, PostService>();
        builder.Services.AddScoped<ICategoryService, CategoryService>();
        builder.Services.AddScoped<ILikeService, LikeService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IImageStorageService, ImageStorageService>();
        builder.Services.AddSingleton<IMarkdownService, MarkdownService>();

        builder.Services.AddControllersWithViews();
        builder.Services.AddAntiforgery();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "blog",
            pattern: "blog/{slug}",
            defaults: new { controller = "Blog", action = "Detail" });

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        await SeedDataAsync(app);

        app.Run();
    }

    private static async Task SeedDataAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();

        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));

        if (!await roleManager.RoleExistsAsync("User"))
            await roleManager.CreateAsync(new IdentityRole("User"));

        var adminEmail = configuration["AdminUser:Email"] ?? "admin@andreslatorre.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = configuration["AdminUser:UserName"] ?? "admin",
                Email = adminEmail,
                DisplayName = "Andrés La Torre",
                Bio = "Desarrollador .NET | Estudiante UNI | Perú",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var adminPassword = configuration["AdminUser:Password"] ?? "Admin@123456";
            var result = await userManager.CreateAsync(adminUser, adminPassword);

            if (result.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "C#", Slug = "csharp", Description = "Artículos sobre C# y .NET" },
                new() { Name = "SQL Server", Slug = "sql-server", Description = "Optimización y consultas SQL" },
                new() { Name = "ASP.NET Core", Slug = "aspnet-core", Description = "Desarrollo web con ASP.NET Core" },
                new() { Name = "Entity Framework", Slug = "entity-framework", Description = "ORM y acceso a datos" },
                new() { Name = "Arquitectura", Slug = "arquitectura", Description = "Patrones y buenas prácticas" },
                new() { Name = "DevOps", Slug = "devops", Description = "CI/CD y despliegue" }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }
    }
}

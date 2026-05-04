using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ✅ هون حط الـ Seed Data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Projects.Any())
    {
        context.Projects.AddRange(
            new Project
            {
                Title = "School Management System",
                Description = "Full system to manage students and teachers",
                ImageUrl = "/assets/img/portfolio/project1.jpg",
                Category = "Full Stack",
                GitHubUrl = "https://github.com/suhibalnajjar7/SchoolManagementSystem.git",
                LiveDemoUrl = "#"
            },
            new Project
            {
                Title = "school-dashboard",
                Description = "System for booking and managing cars",
                ImageUrl = "/assets/img/portfolio/project2.jpg",
                Category = "Full Stack",
                GitHubUrl = "https://github.com/suhibalnajjar7/school-dashboard.git",
                LiveDemoUrl = "#"
            }
        );

        context.SaveChanges();
    }
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
using FutureGeneration.Data;
using FutureGeneration.Models;
using FutureGeneration.Repository;
using FutureGeneration.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<Entites>(e => e
                .UseSqlServer(builder.Configuration.GetConnectionString("FutureGenerationConn"))
                .UseEnumCheckConstraints());

builder.Services.AddScoped<IRepository<Student>, StudentService>();
builder.Services.AddScoped<IRepository<Cource>, CourceService>();
builder.Services.AddScoped<IRepositoryAssignStudent<StudentCource>, StudentService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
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

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<Entites>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        // سجل الخطأ أو تعامل معه حسب الحاجة
        Console.WriteLine($"Error during migration: {ex.Message}");
    }
}

app.Run();

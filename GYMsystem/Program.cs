using GymManagementSystem.DAL.Repositories;
using GYMsystem.Bll;
using GYMsystem.Bll.Services.Classes;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Dal;
using GYMsystem.Dal.DataSeeding;
using GYMsystem.Dal.Repositories.Classes;
using GYMsystem.Dal.Repositories.Iterfaces;
using GYMsystem.DbContext;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IPlanServices, PlanServices>();
builder.Services.AddScoped<IMemberServices, MemberServices>();
builder.Services.AddScoped<ITrainerServices, TrainerServices>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddAutoMapper(M => M.AddProfile(new MappingProfile()));
builder.Services.AddScoped<ISessionServices, SessionServices>();
builder.Services.AddScoped<IHomeService, HomeService>();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddDbContext<GYMDbcontext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using var scope = app.Services.CreateScope();

var _dbcontext = scope.ServiceProvider.GetRequiredService<GYMDbcontext>();
var Logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

var filePath = Path.Combine(app.Environment.ContentRootPath, "WWWroot", "files");

var PendingMigration = _dbcontext.Database.GetPendingMigrationsAsync();

if(!PendingMigration.Result.Any())
{
   await _dbcontext.Database.MigrateAsync();
}

    await GymDataSeeding.SeedAsync(_dbcontext, filePath, Logger);

// Configure the HTTP request pipeline.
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
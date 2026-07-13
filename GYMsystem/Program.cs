using GymManagementSystem.DAL.Repositories;
using GYMsystem.Bll;
using GYMsystem.Bll.Services.Attachment;
using GYMsystem.Bll.Services.Classes;
using GYMsystem.Bll.Services.Interfaces;
using GYMsystem.Dal;
using GYMsystem.Dal.DataSeeding;
using GYMsystem.Dal.Models;
using GYMsystem.Dal.Repositories.Classes;
using GYMsystem.Dal.Repositories.Iterfaces;
using GYMsystem.DbContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<GYMDbcontext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password Settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    // User Settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<GYMDbcontext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IPlanServices, PlanServices>();
builder.Services.AddScoped<IMemberServices, MemberServices>();
builder.Services.AddScoped<ITrainerServices, TrainerServices>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ISessionServices, SessionServices>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IAttachmentSevices, AttachmentServices>();

builder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfile()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var dbContext = services.GetRequiredService<GYMDbcontext>();
    var logger = services.GetRequiredService<ILogger<Program>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

    if (pendingMigrations.Any())
    {
        await dbContext.Database.MigrateAsync();
    }

    var filePath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

    await GymDataSeeding.SeedAsync(dbContext, filePath, logger);

    await IdentityDataSeeding.IdentityDataSeedingAsync(
        userManager,
        roleManager,
        logger);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // مهم جداً
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
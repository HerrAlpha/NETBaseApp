using System.Reflection;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using mindra.Data;
using mindra.Command;
using mindra.Controllers.Library;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------
//  HANDLE CLI COMMAND BEFORE BUILDING APP
// ------------------------------------------
if (args.Length > 0)
{
    CommandHandler.HandleCommand(args);
    return; // Stop app if command executed
}

// ------------------------------------------
//  CORS
// ------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ------------------------------------------
//  SERVICES
// ------------------------------------------
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddControllersWithViews();

// MySQL Connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 26))
    )
);

// Read APP_NAME from .env
var appNameKey = Env.GetString("APP_NAME") ?? "DEFAULT_APP_NAME";
builder.Configuration[appNameKey] = Assembly.GetExecutingAssembly().GetName().Name;

// Scoped Controllers
builder.Services.AddScoped<AuthCheckController>();
builder.Services.AddScoped<StatusCodeController>();

// ------------------------------------------
//  BUILD APP
// ------------------------------------------
var app = builder.Build();

// ------------------------------------------
//  AUTOMATIC MIGRATION + DATABASE SEEDER
// ------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Seed initial data if needed
    DatabaseSeeder.SeedData(dbContext);
}

// ------------------------------------------
//  MIDDLEWARE
// ------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

Console.WriteLine("Connection String: " + builder.Configuration.GetConnectionString("DefaultConnection"));

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();

// ------------------------------------------
//  ROUTING
// ------------------------------------------
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// ------------------------------------------
//  RUN
// ------------------------------------------
app.Run();

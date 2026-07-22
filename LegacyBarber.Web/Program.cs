using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using LegacyBarber.Infraestructura.Data;
using LegacyBarber.Aplicacion.Services;
using LegacyBarber.Infraestructura.Services;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de Base de Datos
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
string connectionString;
if (!string.IsNullOrEmpty(databaseUrl))
{
    var uri = new Uri(databaseUrl);
    var userInfo = uri.UserInfo.Split(':');
    connectionString = $"Host={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]}";
}
else
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
}
builder.Services.AddDbContext<CapponeDbContext>(options =>
    options.UseNpgsql(connectionString,
    b => b.MigrationsAssembly("CapponeSistema.Infraestructura")));

// 2. Configuración de Sesiones y Autenticación
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication("ClienteAuth")
    .AddCookie("ClienteAuth", options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

builder.Services.AddControllersWithViews();

// 3. Inyección de dependencias (Arquitectura Limpia)
builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// 4. Configuración del Pipeline de Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization(); // Se eliminó el duplicado
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 5. Bloque automático de aseguramiento de base de datos
// 5. Bloque automático de aseguramiento de base de datos (Protegido)
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<CapponeDbContext>();
        context.Database.EnsureCreated(); // Intenta crear las tablas y el Seed Data
    }
    catch (Exception ex)
    {
        // Si hay un error de conexión, lo atrapamos para que NO mate a la aplicación (Evita el 500.30)
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error gravísimo al conectar con SQL Server en la nube.");
    }
}
app.Run();
// NECESARIO PARA LAS PRUEBAS DE INTEGRACIÓN:
public partial class Program { }

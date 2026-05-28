using Microsoft.EntityFrameworkCore;
using CapponeSistema.Infraestructura.Data;
using CapponeSistema.Infraestructura.Services;
using CapponeSistema.Aplicacion.Services;

var builder = WebApplication.CreateBuilder(args);

// Configurar la conexión física e indicar que las migraciones se guarden en la capa Web
builder.Services.AddDbContext<CapponeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    b => b.MigrationsAssembly("CapponeSistema.Web")));

// Configuración de Sesiones para seguridad del Administrador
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

// Inyección de dependencias cruzando la arquitectura limpia
builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Bloque automático de aseguramiento de base de datos
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CapponeDbContext>();
    context.Database.EnsureCreated();
}

app.Run();
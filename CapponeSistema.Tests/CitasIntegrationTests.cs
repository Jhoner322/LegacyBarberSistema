using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CapponeSistema.Infraestructura.Data;
using CapponeSistema.Aplicacion.Services.Dtos; // Asegura que este sea el namespace correcto de tu DTO
using Testcontainers.MsSql;
using NUnit.Framework;

namespace CapponeSistema.Tests;

[TestFixture]
public class CitasIntegrationTests
{
    private MsSqlContainer _dbContainer = null!;
    private HttpClient _client = null!;
    private WebApplicationFactory<Program> _factory = null!;

    [OneTimeSetUp]
    public async Task InitializeAsync()
    {
        _dbContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("Admin_Cappone2026!")
            .Build();

        await _dbContainer.StartAsync();

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<CapponeDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                services.AddDbContext<CapponeDbContext>(options =>
                    options.UseSqlServer(_dbContainer.GetConnectionString()));

                using var scope = services.BuildServiceProvider().CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<CapponeDbContext>();
                context.Database.EnsureCreated();
            });
        });

        _client = _factory.CreateClient(); // FALTABA ESTA LÍNEA AQUÍ
    } // <-- ¡AQUÍ CERRABAS EL MÉTODO QUE TE FALTABA!

    [OneTimeTearDown]
    public async Task DisposeAsync()
    {
        if (_client != null) _client.Dispose();
        if (_factory != null) _factory.Dispose();
        if (_dbContainer != null) await _dbContainer.DisposeAsync();
    }

    // 1. Happy Path (RF-02)
    [Test]
    public async Task ReservarCita_ConDatosValidos_Retorna201()
    {
        var nuevaReserva = new ReservaRequest { ServicioId = 1, BarberoId = 1, Fecha = DateTime.Today.AddDays(1), Hora = "10:00", NombreCliente = "Luis Balbin", Telefono = "987654321" };
        var response = await _client.PostAsJsonAsync("/api/reservas", nuevaReserva);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created) | Is.EqualTo(HttpStatusCode.OK));
    }
     
    // 2. Concurrencia (INV-01)
    [Test]
    public async Task ReservarCita_Duplicada_Retorna400()
    {
        var reserva = new ReservaRequest { ServicioId = 1, BarberoId = 1, Fecha = DateTime.Today.AddDays(1), Hora = "10:00", NombreCliente = "Luis", Telefono = "111111111" };
        await _client.PostAsJsonAsync("/api/reservas", reserva);
        var response2 = await _client.PostAsJsonAsync("/api/reservas", reserva);
        Assert.That(response2.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // 3. Validación Fecha (INV-02)
    [Test]
    public async Task ReservarCita_FechaPasada_Retorna400()
    {
        var reserva = new ReservaRequest { ServicioId = 1, BarberoId = 1, Fecha = DateTime.Today.AddDays(-1), Hora = "10:00", NombreCliente = "Luis", Telefono = "111111111" };
        var response = await _client.PostAsJsonAsync("/api/reservas", reserva);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // 4. Validación Teléfono (INV-03)
    [Test]
    public async Task ReservarCita_TelefonoInvalido_Retorna400()
    {
        var reserva = new ReservaRequest { ServicioId = 1, BarberoId = 1, Fecha = DateTime.Today.AddDays(1), Hora = "10:00", NombreCliente = "Luis", Telefono = "123" };
        var response = await _client.PostAsJsonAsync("/api/reservas", reserva);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    // 5. Validación Estado para Reseña (INV-13)
    [Test]
    public async Task EnviarResenia_SinCitaCompletada_Retorna400()
    {
        var response = await _client.PostAsJsonAsync("/api/resenias", new { CitaId = 99, Calificacion = 5 });
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest) | Is.EqualTo(HttpStatusCode.NotFound));
    }
    // (Asegúrate de copiar el resto de tus tests igual...)
}


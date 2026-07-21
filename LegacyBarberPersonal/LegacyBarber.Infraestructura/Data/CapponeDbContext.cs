using LegacyBarber.Dominio.Models;
using Microsoft.EntityFrameworkCore;

namespace LegacyBarber.Infraestructura.Data
{
    public class CapponeDbContext : DbContext
    {
        // Este constructor es el que utiliza el contenedor de dependencias (DI)
        // tanto en el entorno de producci�n como en el contenedor ef�mero de Testcontainers.
        public CapponeDbContext(DbContextOptions<CapponeDbContext> options) : base(options) { }

        public DbSet<Barbero> Barberos => Set<Barbero>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<HorarioBarbero> HorariosBarbero => Set<HorarioBarbero>();
        public DbSet<Cita> Citas => Set<Cita>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<Resenia> Resenias => Set<Resenia>();
        public DbSet<ClienteUser> ClientesUsers => Set<ClienteUser>();

        public object Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // INV-01: Evita reservas dobles por concurrencia
            modelBuilder.Entity<Cita>()
                .HasIndex(c => new { c.BarberoId, c.Fecha, c.HoraInicio })
                .IsUnique();

            // INV-12 y INV-15: Configuraci�n expl�cita de relaciones 1:1
            // Relaci�n Cita -> Pago
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Pago)
                .WithOne(p => p.Cita)
                .HasForeignKey<Pago>(p => p.CitaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Cita -> Resenia
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Resenia)
                .WithOne(r => r.Cita)
                .HasForeignKey<Resenia>(r => r.CitaId)
                .OnDelete(DeleteBehavior.NoAction);

            // Índices únicos
            modelBuilder.Entity<Pago>().HasIndex(p => p.CitaId).IsUnique();
            modelBuilder.Entity<Resenia>().HasIndex(r => r.CitaId).IsUnique();

            // --- Seed Data (Mant�nlo aqu�, es excelente para que las pruebas tengan datos iniciales) ---
            modelBuilder.Entity<Barbero>().HasData(
                new Barbero { Id = 1, Nombre = "Carlos López", Especialidad = "Especialista en cortes clásicos", Avatar = "👨‍🦱", Activo = true },
                new Barbero { Id = 2, Nombre = "Miguel Torres", Especialidad = "Especialista en diseños modernos", Avatar = "👨‍🦰", Activo = true }
            );

            modelBuilder.Entity<Servicio>().HasData(
                new Servicio { Id = 1, Nombre = "Corte Clásico", Descripcion = "El corte tradicional que nunca pasa de moda.", Precio = 25.00m, DuracionMin = 30, Emoji = "✂️", Activo = true },
                new Servicio { Id = 2, Nombre = "Corte Moderno", Descripcion = "Diseños frescos y actuales. Fade, undercut.", Precio = 30.00m, DuracionMin = 45, Emoji = "💈", Activo = true },
                new Servicio { Id = 3, Nombre = "Arreglo de Barba", Descripcion = "Perfilado y afeitado profesional de tu barba.", Precio = 20.00m, DuracionMin = 20, Emoji = "🧔", Activo = true },
                new Servicio { Id = 4, Nombre = "Combo Corte + Barba", Descripcion = "La experiencia completa a precio especial.", Precio = 45.00m, DuracionMin = 60, Emoji = "💇‍♂️", Activo = true }
            );

            // Generaci�n autom�tica de horarios base (Lunes a S�bado de 09:00 AM)
            int horarioId = 1;
            for (int bId = 1; bId <= 2; bId++)
            {
                for (int dia = 1; dia <= 6; dia++)
                {
                    modelBuilder.Entity<HorarioBarbero>().HasData(
                        new HorarioBarbero
                        {
                            Id = horarioId++,
                            BarberoId = bId,
                            DiaSemana = dia,
                            HoraInicio = new TimeSpan(9, 0, 0),
                            HoraFin = dia == 6 ? new TimeSpan(17, 0, 0) : new TimeSpan(19, 30, 0)
                        }
                    );
                }
            }
        }
    }
}

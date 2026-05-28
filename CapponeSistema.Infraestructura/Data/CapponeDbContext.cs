using CapponeSistema.Dominio.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace CapponeSistema.Infraestructura.Data
{
    public class CapponeDbContext : DbContext
    {
        public CapponeDbContext(DbContextOptions<CapponeDbContext> options) : base(options) { }

        public DbSet<Barbero> Barberos => Set<Barbero>();
        public DbSet<Servicio> Servicios => Set<Servicio>();
        public DbSet<HorarioBarbero> HorariosBarbero => Set<HorarioBarbero>();
        public DbSet<Cita> Citas => Set<Cita>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<Reseña> Reseñas => Set<Reseña>();

        // Añadir el set de datos para los clientes registrados
        public DbSet<ClienteUser> ClientesUsers => Set<ClienteUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // INV-01: Evita que dos clientes ocupen el mismo slot con el mismo barbero
            modelBuilder.Entity<Cita>()
                .HasIndex(c => new { c.BarberoId, c.Fecha, c.HoraInicio })
                .IsUnique();

            modelBuilder.Entity<Pago>().HasIndex(p => p.CitaId).IsUnique();
            modelBuilder.Entity<Reseña>().HasIndex(r => r.CitaId).IsUnique();

            // Seed Data Inicial para Laboratorio y Demo
            modelBuilder.Entity<Barbero>().HasData(
                new Barbero { Id = 1, Nombre = "Carlos López", Especialidad = "Especialista en cortes clásicos", Avatar = "👨‍🦱" },
                new Barbero { Id = 2, Nombre = "Miguel Torres", Especialidad = "Especialista en diseños modernos", Avatar = "👨‍🦰" }
            );

            modelBuilder.Entity<Servicio>().HasData(
                new Servicio { Id = 1, Nombre = "Corte Clásico", Descripcion = "El corte tradicional que nunca pasa de moda.", Precio = 25.00m, DuracionMin = 30, Emoji = "✂️" },
                new Servicio { Id = 2, Nombre = "Corte Moderno", Descripcion = "Diseños frescos y actuales. Fade, undercut.", Precio = 30.00m, DuracionMin = 45, Emoji = "💈" },
                new Servicio { Id = 3, Nombre = "Arreglo de Barba", Descripcion = "Perfilado y afeitado profesional de tu barba.", Precio = 20.00m, DuracionMin = 20, Emoji = "🪒" },
                new Servicio { Id = 4, Nombre = "Combo Corte + Barba", Descripcion = "La experiencia completa a precio especial.", Precio = 45.00m, DuracionMin = 60, Emoji = "👑" }
            );

            // Generación automática de horarios base (Lunes a Sábado de 09:00 AM)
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
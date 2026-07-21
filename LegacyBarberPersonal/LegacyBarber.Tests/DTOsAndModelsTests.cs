using NUnit.Framework;
using LegacyBarber.Dominio.Models;
using LegacyBarber.Aplicacion.Services.Dtos;

namespace LegacyBarber.Tests
{
    [TestFixture]
    public class DTOsAndModelsTests
    {
        // ============================================================
        // PRUEBAS: ReservaRequest DTO
        // ============================================================

        [Test]
        public void ReservaRequest_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var request = new ReservaRequest
            {
                ServicioId = 1,
                BarberoId = 2,
                Fecha = DateTime.Today.AddDays(1),
                Hora = "10:30",
                NombreCliente = "Juan Pérez",
                Telefono = "987654321",
                Email = "juan@example.com"
            };

            Assert.Multiple(() =>
            {
                Assert.That(request.ServicioId, Is.EqualTo(1));
                Assert.That(request.BarberoId, Is.EqualTo(2));
                Assert.That(request.Hora, Is.EqualTo("10:30"));
                Assert.That(request.NombreCliente, Is.EqualTo("Juan Pérez"));
                Assert.That(request.Telefono, Is.EqualTo("987654321"));
                Assert.That(request.Email, Is.EqualTo("juan@example.com"));
            });
        }

        [Test]
        public void ReservaRequest_ConValoresDefault_RetornaValoresCorrectos()
        {
            var request = new ReservaRequest();

            Assert.Multiple(() =>
            {
                Assert.That(request.ServicioId, Is.EqualTo(0));
                Assert.That(request.BarberoId, Is.EqualTo(0));
                Assert.That(request.Hora, Is.Null.Or.Empty);
                Assert.That(request.NombreCliente, Is.Null.Or.Empty);
            });
        }

        // ============================================================
        // PRUEBAS: ReseniaDto
        // ============================================================

        [Test]
        public void ReseniaDto_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var resenia = new ReseniaDto
            {
                CitaId = 5,
                Calificacion = 4,
                Comentario = "Excelente servicio"
            };

            Assert.Multiple(() =>
            {
                Assert.That(resenia.CitaId, Is.EqualTo(5));
                Assert.That(resenia.Calificacion, Is.EqualTo(4));
                Assert.That(resenia.Comentario, Is.EqualTo("Excelente servicio"));
            });
        }

        [Test]
        public void ReseniaDto_CalificacionValida_RangoEntre1Y5()
        {
            for (byte i = 1; i <= 5; i++)
            {
                var resenia = new ReseniaDto { Calificacion = i };
                Assert.That(resenia.Calificacion, Is.GreaterThanOrEqualTo(1).And.LessThanOrEqualTo(5));
            }
        }

        // ============================================================
        // PRUEBAS: Entidad Cita
        // ============================================================

        [Test]
        public void Cita_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var cita = new Cita
            {
                Id = 1,
                Codigo = "C000001",
                BarberoId = 1,
                ServicioId = 1,
                NombreCliente = "Test Cliente",
                Telefono = "987654321",
                Fecha = DateTime.Today.AddDays(1),
                HoraInicio = new TimeSpan(10, 0, 0),
                HoraFin = new TimeSpan(10, 30, 0),
                Estado = "pendiente",
                Precio = 25m
            };

            Assert.Multiple(() =>
            {
                Assert.That(cita.Id, Is.EqualTo(1));
                Assert.That(cita.Codigo, Is.EqualTo("C000001"));
                Assert.That(cita.BarberoId, Is.EqualTo(1));
                Assert.That(cita.Estado, Is.EqualTo("pendiente"));
                Assert.That(cita.Precio, Is.EqualTo(25m));
            });
        }

        [Test]
        public void Cita_EstadoDefault_RetornaEstadoPendiente()
        {
            var cita = new Cita { NombreCliente = "Test", Telefono = "987654321" };
            Assert.That(cita.Estado, Is.EqualTo("pendiente"));
        }

        [Test]
        public void Cita_FechaCreacionDefault_RetornaDateTimeActual()
        {
            var cita = new Cita();
            var diferencia = (DateTime.Now - cita.FechaCreacion).TotalSeconds;
            Assert.That(diferencia, Is.LessThan(5), "La fecha de creación debe ser reciente");
        }

        [Test]
        public void Cita_CambiarEstado_ActualizaCorrectamente()
        {
            var cita = new Cita { Estado = "pendiente" };
            cita.Estado = "confirmada";

            Assert.That(cita.Estado, Is.EqualTo("confirmada"));
        }

        [Test]
        public void Cita_CalcularDuracion_RetornaDuracionCorrecta()
        {
            var cita = new Cita
            {
                HoraInicio = new TimeSpan(10, 0, 0),
                HoraFin = new TimeSpan(10, 30, 0)
            };

            var duracion = cita.HoraFin - cita.HoraInicio;
            Assert.That(duracion.TotalMinutes, Is.EqualTo(30));
        }

        // ============================================================
        // PRUEBAS: Entidad Resenia
        // ============================================================

        [Test]
        public void Resenia_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var resenia = new Resenia
            {
                Id = 1,
                CitaId = 5,
                BarberoId = 1,
                Calificacion = 5,
                Comentario = "Excelente trabajo",
                FechaResenia = DateTime.Now
            };

            Assert.Multiple(() =>
            {
                Assert.That(resenia.Id, Is.EqualTo(1));
                Assert.That(resenia.CitaId, Is.EqualTo(5));
                Assert.That(resenia.Calificacion, Is.EqualTo(5));
                Assert.That(resenia.Comentario, Is.EqualTo("Excelente trabajo"));
            });
        }

        [Test]
        public void Resenia_FechaReseniaDefault_RetornaDateTimeActual()
        {
            var resenia = new Resenia();
            var diferencia = (DateTime.Now - resenia.FechaResenia).TotalSeconds;
            Assert.That(diferencia, Is.LessThan(5));
        }

        [Test]
        public void Resenia_CalificacionMaxima_Retorna5()
        {
            var resenia = new Reseña { Calificacion = 5 };
            Assert.That(resenia.Calificacion, Is.EqualTo(5));
        }

        [Test]
        public void Resenia_CalificacionMinima_Retorna1()
        {
            var resenia = new Reseña { Calificacion = 1 };
            Assert.That(resenia.Calificacion, Is.EqualTo(1));
        }

        // ============================================================
        // PRUEBAS: Entidad Barbero
        // ============================================================

        [Test]
        public void Barbero_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var barbero = new Barbero
            {
                Id = 1,
                Nombre = "Carlos López",
                Especialidad = "Clásico",
                Avatar = "👨‍🦱",
                Activo = true
            };

            Assert.Multiple(() =>
            {
                Assert.That(barbero.Id, Is.EqualTo(1));
                Assert.That(barbero.Nombre, Is.EqualTo("Carlos López"));
                Assert.That(barbero.Especialidad, Is.EqualTo("Clásico"));
                Assert.That(barbero.Activo, Is.True);
            });
        }

        // ============================================================
        // PRUEBAS: Entidad Servicio
        // ============================================================

        [Test]
        public void Servicio_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var servicio = new Servicio
            {
                Id = 1,
                Nombre = "Corte Clásico",
                Descripcion = "Corte tradicional",
                Precio = 25m,
                DuracionMin = 30,
                Emoji = "✂️",
                Activo = true
            };

            Assert.Multiple(() =>
            {
                Assert.That(servicio.Id, Is.EqualTo(1));
                Assert.That(servicio.Nombre, Is.EqualTo("Corte Clásico"));
                Assert.That(servicio.Precio, Is.EqualTo(25m));
                Assert.That(servicio.DuracionMin, Is.EqualTo(30));
                Assert.That(servicio.Activo, Is.True);
            });
        }

        // ============================================================
        // PRUEBAS: Entidad Pago
        // ============================================================

        [Test]
        public void Pago_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var pago = new Pago
            {
                Id = 1,
                CitaId = 5,
                Metodo = "Efectivo",
                Monto = 25m,
                FechaPago = DateTime.Now,
                Observacion = "Pago recibido"
            };

            Assert.Multiple(() =>
            {
                Assert.That(pago.Id, Is.EqualTo(1));
                Assert.That(pago.CitaId, Is.EqualTo(5));
                Assert.That(pago.Metodo, Is.EqualTo("Efectivo"));
                Assert.That(pago.Monto, Is.EqualTo(25m));
            });
        }

        [Test]
        public void Pago_MetodoDefault_RetornaEfectivo()
        {
            var pago = new Pago();
            Assert.That(pago.Metodo, Is.EqualTo("Efectivo"));
        }

        // ============================================================
        // PRUEBAS: Entidad ClienteUser
        // ============================================================

        [Test]
        public void ClienteUser_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var cliente = new ClienteUser
            {
                Id = 1,
                Nombre = "Juan Pérez",
                Email = "juan@example.com",
                Password = "pass123",
                Telefono = "987654321"
            };

            Assert.Multiple(() =>
            {
                Assert.That(cliente.Id, Is.EqualTo(1));
                Assert.That(cliente.Nombre, Is.EqualTo("Juan Pérez"));
                Assert.That(cliente.Email, Is.EqualTo("juan@example.com"));
                Assert.That(cliente.Telefono, Is.EqualTo("987654321"));
            });
        }

        // ============================================================
        // PRUEBAS: Entidad HorarioBarbero
        // ============================================================

        [Test]
        public void HorarioBarbero_PropiedadesAsignadas_RetornaValoresCorrectos()
        {
            var horario = new HorarioBarbero
            {
                Id = 1,
                BarberoId = 1,
                DiaSemana = 1,
                HoraInicio = new TimeSpan(9, 0, 0),
                HoraFin = new TimeSpan(18, 0, 0)
            };

            Assert.Multiple(() =>
            {
                Assert.That(horario.Id, Is.EqualTo(1));
                Assert.That(horario.BarberoId, Is.EqualTo(1));
                Assert.That(horario.DiaSemana, Is.EqualTo(1));
                Assert.That(horario.HoraInicio, Is.EqualTo(new TimeSpan(9, 0, 0)));
            });
        }

        [Test]
        public void HorarioBarbero_CalcularHorasDisponibles_RetornaHorasCorrectas()
        {
            var horario = new HorarioBarbero
            {
                HoraInicio = new TimeSpan(9, 0, 0),
                HoraFin = new TimeSpan(17, 0, 0)
            };

            var duracion = horario.HoraFin - horario.HoraInicio;
            Assert.That(duracion.TotalHours, Is.EqualTo(8));
        }

        // ============================================================
        // PRUEBAS: Validaciones de Dominio
        // ============================================================

        [Test]
        public void Cita_CodigoVacio_RetornaStringVacio()
        {
            var cita = new Cita { Codigo = "" };
            Assert.That(cita.Codigo, Is.EqualTo(""));
        }

        [Test]
        public void Cita_PrecioNegativo_RetornaValorNegativo()
        {
            var cita = new Cita { Precio = -10m };
            Assert.That(cita.Precio, Is.LessThan(0));
        }

        [Test]
        public void Resenia_ComentarioVacio_RetornaNull()
        {
            var resenia = new Reseña { Comentario = null };
            Assert.That(resenia.Comentario, Is.Null);
        }

        [Test]
        public void Pago_MontoZero_RetornaZero()
        {
            var pago = new Pago { Monto = 0m };
            Assert.That(pago.Monto, Is.EqualTo(0m));
        }
    }
}


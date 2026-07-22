# FASE DE DISEÑO — LegacyBarber
## Sistema Web de Reservas para Barbería Legacy Barber

**Metodología:** Scrum + Specification Driven Development (SDD)

| Campo | Detalle |
|---|---|
| **Curso** | IS-487 — Gestión de Riesgos TI y Seguridad |
| **Docente** | Ing. Richard Zapata Casaverde |
| **Institución** | Universidad Nacional de San Cristóbal de Huamanga |
| **Stack Tecnológico** | ASP.NET Core MVC 8.0 \| EF Core 8.0 \| PostgreSQL |
| **Tipo de Sistema** | Aplicación Web Monolítica (NO es SaaS multi-tenant) |
| **Versión** | 1.0 — Diseño Completo |
| **Fecha** | Mayo 2026 |

---

## Tabla de Contenidos

1. [Script de Base de Datos](#1-script-de-base-de-datos)
2. [Arquitectura del Sistema](#2-arquitectura-del-sistema)
3. [Prototipo — Stitch](#3-prototipo--stitch)

---

## 1. Script de Base de Datos

> **Motor:** PostgreSQL
> **Base de datos:** `LegacyBarberDB`
> **Estrategia:** Code-First con EF Core 8.0 — el script refleja exactamente las migraciones que genera `Add-Migration InitialCreate` + `Update-Database`.

### 1.1 Creación de la base de datos y tablas

```sql
-- ============================================================
-- LEGACY BARBER DB — Script de creación completo
-- Motor:   PostgreSQL
-- ORM:     Entity Framework Core 8.0 (Code-First)
-- Versión: 1.0 | Mayo 2026
-- ============================================================

-- ============================================================
-- TABLA: Barberos
-- Almacena los especialistas que atienden citas.
-- INV-05: Solo barberos con Activo = 1 pueden recibir reservas.
-- ============================================================
CREATE TABLE Barberos (
    Id             INT           IDENTITY(1,1) PRIMARY KEY,
    Nombre         NVARCHAR(100) NOT NULL,
    Especialidad   NVARCHAR(150) NOT NULL,
    Avatar         NVARCHAR(10)  NOT NULL DEFAULT '✂️',  -- emoji representativo
    Activo         BIT           NOT NULL DEFAULT 1,
    FechaRegistro  TIMESTAMP     NOT NULL DEFAULT NOW()
);
GO

-- ============================================================
-- TABLA: Servicios
-- Catálogo de servicios ofrecidos por la barbería.
-- INV-04: Solo servicios con Activo = 1 aparecen en el formulario público.
-- ============================================================
CREATE TABLE Servicios (
    Id           INT             IDENTITY(1,1) PRIMARY KEY,
    Nombre       NVARCHAR(100)   NOT NULL,
    Descripcion  NVARCHAR(300)   NOT NULL,
    Precio       DECIMAL(10, 2)  NOT NULL CHECK (Precio > 0),
    DuracionMin  INT             NOT NULL CHECK (DuracionMin > 0),
    Emoji        NVARCHAR(10)    NOT NULL DEFAULT '✂️',
    Activo       BIT             NOT NULL DEFAULT 1
);
GO

-- ============================================================
-- TABLA: HorariosBarbero
-- Define los días y bloques horarios en que cada barbero atiende.
-- INV-06: La hora de reserva debe estar dentro de este rango.
-- ============================================================
CREATE TABLE HorariosBarbero (
    Id          SERIAL PRIMARY KEY,
    BarberoId   INT  NOT NULL REFERENCES Barberos(Id) ON DELETE CASCADE,
    DiaSemana   INT  NOT NULL CHECK (DiaSemana BETWEEN 0 AND 6),
                     -- 0 = Domingo, 1 = Lunes, ..., 6 = Sábado
    HoraInicio  TIME NOT NULL,
    HoraFin     TIME NOT NULL,
    CONSTRAINT CHK_Horario_Valido CHECK (HoraFin > HoraInicio)
);
GO

-- ============================================================
-- TABLA: Citas
-- Núcleo del sistema. Registra cada reserva realizada.
-- INV-01: UNIQUE (BarberoId, Fecha, HoraInicio) — sin duplicados.
-- INV-02: Fecha >= GETDATE() — solo fechas futuras.
-- INV-03: Telefono con exactamente 9 dígitos.
-- ============================================================
CREATE TABLE Citas (
    Id             SERIAL        PRIMARY KEY,
    Codigo         VARCHAR(10)   NOT NULL UNIQUE,
    BarberoId      INT           NOT NULL REFERENCES Barberos(Id),
    ServicioId     INT           NOT NULL REFERENCES Servicios(Id),
    NombreCliente  VARCHAR(100)  NOT NULL,
    Telefono       VARCHAR(9)    NOT NULL,
    Email          VARCHAR(200)  NULL,
    Fecha          DATE          NOT NULL,
    HoraInicio     TIME          NOT NULL,
    HoraFin        TIME          NOT NULL,
    Estado         VARCHAR(20)   NOT NULL DEFAULT 'pendiente'
                                 CHECK (Estado IN ('pendiente','confirmada','completada','cancelada')),
    Precio         DECIMAL(10,2) NOT NULL,
    FechaCreacion  TIMESTAMP     NOT NULL DEFAULT NOW(),
    FechaModifica  TIMESTAMP     NULL,

    -- INV-01: Un barbero no puede tener dos citas activas en el mismo horario
    CONSTRAINT UQ_Cita_Barbero_Fecha_Hora
        UNIQUE (BarberoId, Fecha, HoraInicio),

    -- INV-03: Teléfono exactamente 9 dígitos numéricos
    CONSTRAINT CHK_Telefono_9Digitos
        CHECK (Telefono ~ '^[0-9]{9}$'),

    -- INV-02: Fecha de reserva no puede ser en el pasado
    CONSTRAINT CHK_Fecha_Futura
        CHECK (Fecha >= CURRENT_DATE)
);
GO

-- ============================================================
-- TABLA: Pagos
-- Registra el pago asociado a cada cita.
-- INV-11: Solo citas confirmadas o completadas pueden tener pago.
-- INV-12: Relación 1:1 con Citas (UNIQUE en CitaId).
-- INV-10: Monto debe coincidir con el precio del servicio.
-- ============================================================
CREATE TABLE Pagos (
    Id          SERIAL          PRIMARY KEY,
    CitaId      INT             NOT NULL REFERENCES Citas(Id) ON DELETE CASCADE,
    Metodo      VARCHAR(20)     NOT NULL CHECK (Metodo IN ('Yape','Efectivo')),
    Monto       DECIMAL(10, 2)  NOT NULL CHECK (Monto > 0),
    FechaPago   TIMESTAMP       NOT NULL DEFAULT NOW(),
    Observacion VARCHAR(300)    NULL,

    -- INV-12: Una cita tiene como máximo un pago
    CONSTRAINT UQ_Pago_Cita UNIQUE (CitaId)
);
GO

-- ============================================================
-- TABLA: Resenias
-- Calificación y comentario del cliente tras el servicio.
-- INV-13: Solo citas completadas pueden tener reseña.
-- INV-14: Calificacion entre 1 y 5 (inclusive).
-- INV-15: Relación 1:1 con Citas (UNIQUE en CitaId).
-- ============================================================
CREATE TABLE Resenias (
    Id             SERIAL        PRIMARY KEY,
    CitaId         INT           NOT NULL REFERENCES Citas(Id) ON DELETE CASCADE,
    BarberoId      INT           NOT NULL REFERENCES Barberos(Id),
    Calificacion   SMALLINT      NOT NULL CHECK (Calificacion BETWEEN 1 AND 5),
    Comentario     VARCHAR(500)  NULL,
    FechaResenia   TIMESTAMP     NOT NULL DEFAULT NOW(),

    -- INV-15: Una cita tiene como máximo una reseña
    CONSTRAINT UQ_Resenia_Cita UNIQUE (CitaId)
);
GO

-- ============================================================
-- ÍNDICES de rendimiento
-- Optimizan las consultas más frecuentes del sistema.
-- ============================================================

-- Consultas de disponibilidad (UC-01, UC-02): filtro por barbero + fecha
CREATE INDEX IX_Citas_Barbero_Fecha ON Citas (BarberoId, Fecha);
CREATE INDEX IX_Citas_Fecha_Estado ON Citas (Fecha, Estado);
CREATE INDEX IX_Citas_Codigo ON Citas (Codigo);
CREATE INDEX IX_Pagos_FechaPago ON Pagos (FechaPago);

-- ============================================================
-- VISTAS SQL para reportes (US-019)
-- Corresponden a las entidades mapeadas en ReporteService.
-- ============================================================

-- Vista: Ingresos por barbero (UC-10)
CREATE VIEW v_ingresos_barbero AS
SELECT
    b."Id"          AS BarberoId,
    b."Nombre"      AS Barbero,
    COUNT(p."Id")   AS TotalCitas,
    SUM(p."Monto")  AS IngresoTotal,
    CAST(p."FechaPago" AS DATE) AS Fecha
FROM "Pagos" p
INNER JOIN "Citas" c ON c."Id" = p."CitaId"
INNER JOIN "Barberos" b ON b."Id" = c."BarberoId"
GROUP BY b."Id", b."Nombre", CAST(p."FechaPago" AS DATE);

-- Vista: Popularidad de servicios (UC-10)
CREATE VIEW v_popularidad_servicios AS
SELECT
    s."Id"         AS ServicioId,
    s."Nombre"     AS Servicio,
    s."Precio",
    COUNT(c."Id")  AS VecesReservado,
    SUM(CASE WHEN c."Estado" = 'completada' THEN 1 ELSE 0 END) AS VecesCompletado
FROM "Servicios" s
LEFT JOIN "Citas" c ON c."ServicioId" = s."Id" AND c."Estado" != 'cancelada'
GROUP BY s."Id", s."Nombre", s."Precio";

-- Vista: Agenda diaria (UC-07, UC-08 — Dashboard)
CREATE VIEW v_agenda AS
SELECT
    c."Id",
    c."Codigo",
    c."Fecha",
    c."HoraInicio",
    c."HoraFin",
    c."NombreCliente",
    c."Telefono",
    c."Estado",
    c."Precio",
    b."Nombre" AS Barbero,
    s."Nombre" AS Servicio,
    s."Emoji"  AS ServicioEmoji
FROM "Citas" c
INNER JOIN "Barberos" b ON b."Id" = c."BarberoId"
INNER JOIN "Servicios" s ON s."Id" = c."ServicioId";

-- ============================================================
-- TRIGGER: Recalcular promedio de calificación del barbero
-- Se dispara al insertar una nueva reseña (UC-11).
-- Almacena el promedio en una columna calculada a demanda;
-- la consulta real se hace con AVG() en ReseniaService,
-- pero este trigger sirve como ejemplo de lógica de BD.
-- ============================================================
-- Nota: En la implementación EF Core, el promedio se calcula
-- con LINQ: context.Resenias.Where(r => r.BarberoId == id).Average(r => r.Calificacion)
-- No se usa trigger en producción para mantener la lógica en la capa de servicio.

-- ============================================================
-- STORED PROCEDURE: Cancelar cita y liberar horario (UC-03)
-- Garantiza atomicidad: cancela la cita en una sola transacción.
-- INV-08: No permite cancelar citas completadas.
-- INV-09: Libera el horario del barbero automáticamente.
-- ============================================================
CREATE OR REPLACE FUNCTION sp_cancelar_cita(p_cita_id INT)
RETURNS TEXT AS $$
DECLARE
    v_estado VARCHAR(20);
BEGIN
    SELECT "Estado" INTO v_estado FROM "Citas" WHERE "Id" = p_cita_id;

    IF NOT FOUND THEN
        RETURN 'ERROR: Cita no encontrada';
    END IF;

    IF v_estado = 'completada' THEN
        RETURN 'ERROR: No se puede cancelar una cita completada';
    END IF;

    IF v_estado = 'cancelada' THEN
        RETURN 'ERROR: La cita ya está cancelada';
    END IF;

    UPDATE "Citas"
    SET "Estado" = 'cancelada', "FechaModifica" = NOW()
    WHERE "Id" = p_cita_id;

    RETURN 'OK: Cita cancelada exitosamente';
END;
$$ LANGUAGE plpgsql;

-- ============================================================
-- SEED DATA — Datos iniciales para desarrollo y demo
-- Corresponde al SeedData.cs en la capa Data/
-- ============================================================

-- Barberos demo
INSERT INTO Barberos (Nombre, Especialidad, Avatar, Activo) VALUES
('Carlos López',  'Especialista en cortes clásicos',  '👨‍🦱', 1),
('Miguel Torres', 'Especialista en diseños modernos', '👨‍🦰', 1);

-- Servicios demo
INSERT INTO Servicios (Nombre, Descripcion, Precio, DuracionMin, Emoji, Activo) VALUES
('Corte Clásico',      'El corte tradicional que nunca pasa de moda. Precisión y estilo clásico.', 25.00, 30, '✂️',  1),
('Corte Moderno',      'Diseños frescos y actuales. Fade, undercut, texturas modernas.',            30.00, 45, '💈',  1),
('Arreglo de Barba',   'Perfilado, afeitado y arreglo profesional de tu barba.',                   20.00, 20, '🪒',  1),
('Combo Corte + Barba','La experiencia completa. Corte + arreglo de barba a precio especial.',     45.00, 60, '👑',  1);

-- Horarios de barberos (Lun-Vie 9:00-19:30 | Sáb 9:00-17:00)
-- DiaSemana: 1=Lunes, 2=Martes, 3=Miércoles, 4=Jueves, 5=Viernes, 6=Sábado
INSERT INTO HorariosBarbero (BarberoId, DiaSemana, HoraInicio, HoraFin)
SELECT b.Id, d.DiaSemana, d.HoraInicio, d.HoraFin
FROM Barberos b
CROSS JOIN (
    SELECT 1 AS DiaSemana, '09:00' AS HoraInicio, '19:30' AS HoraFin UNION ALL
    SELECT 2, '09:00', '19:30' UNION ALL
    SELECT 3, '09:00', '19:30' UNION ALL
    SELECT 4, '09:00', '19:30' UNION ALL
    SELECT 5, '09:00', '19:30' UNION ALL
    SELECT 6, '09:00', '17:00'
) d;

-- Citas demo (referenciando a los barberos y servicios insertados)
-- Nota: en producción la restricción CHK_Fecha_Futura impedirá insertar fechas pasadas;
-- para el seed data se desactiva temporalmente o se usa la capa de aplicación.
INSERT INTO "Citas" ("Codigo", "BarberoId", "ServicioId", "NombreCliente", "Telefono", "Email", "Fecha", "HoraInicio", "HoraFin", "Estado", "Precio") VALUES
('C000001', 1, 1, 'Juan Huamán',    '987654321', 'juan@email.com', CURRENT_DATE, '10:00', '10:30', 'confirmada', 25.00),
('C000002', 2, 4, 'Pedro Quispe',   '976543210', NULL,             CURRENT_DATE, '11:30', '12:30', 'pendiente',  45.00),
('C000003', 2, 2, 'Luis Flores',    '965432109', 'luis@email.com', CURRENT_DATE + 1, '14:00', '14:45', 'pendiente', 30.00),
('C000007', 1, 4, 'Renzo Palomino', '921098765', NULL,             CURRENT_DATE + 2, '15:00', '16:00', 'pendiente', 45.00);
```

### 1.2 Correspondencia con el modelo EF Core (C#)

La siguiente tabla muestra cómo cada tabla SQL se mapea en las clases del dominio:

| Tabla SQL | Clase C# | DbSet en LegacyBarberDbContext |
|---|---|---|
| `Barberos` | `Models/Barbero.cs` | `DbSet<Barbero> Barberos` |
| `Servicios` | `Models/Servicio.cs` | `DbSet<Servicio> Servicios` |
| `HorariosBarbero` | `Models/HorarioBarbero.cs` | `DbSet<HorarioBarbero> HorariosBarbero` |
| `Citas` | `Models/Cita.cs` | `DbSet<Cita> Citas` |
| `Pagos` | `Models/Pago.cs` | `DbSet<Pago> Pagos` |
| `Resenias` | `Models/Reseña.cs` | `DbSet<Reseña> Reseñas` |

Las restricciones `UNIQUE` del script se declaran en `CapponeDbContext.OnModelCreating()`:

```csharp
// Restricción INV-01 en EF Core
modelBuilder.Entity<Cita>()
    .HasIndex(c => new { c.BarberoId, c.Fecha, c.HoraInicio })
    .IsUnique();

// Restricción INV-12: un pago por cita
modelBuilder.Entity<Pago>()
    .HasIndex(p => p.CitaId)
    .IsUnique();

// Restricción INV-15: una reseña por cita
modelBuilder.Entity<Resenia>()
    .HasIndex(r => r.CitaId)
    .IsUnique();
```

---

## 2. Arquitectura del Sistema

> **Nota:** Esta sección describe verbalmente la arquitectura para su representación gráfica en **Lucidchart**. Incluye todos los componentes, capas, flujos de datos y relaciones necesarios para el diagrama.

### 2.1 Visión General

LegacyBarber es una **aplicación web monolítica de 3 capas** ejecutada íntegramente en una sola PC de laboratorio. No tiene despliegue en la nube ni múltiples servidores. El diagrama de arquitectura debe mostrar tres bloques apilados verticalmente más los actores externos.

### 2.2 Actores externos (extremo superior del diagrama)

Dibujar dos actores en la parte superior:

- **Cliente (usuario móvil/PC):** accede desde Google Chrome o Edge a `https://localhost:7001`. Usa el formulario de reservas.
- **Administrador (dueño de la barbería):** accede desde el mismo navegador a `https://localhost:7001/admin`. Gestiona citas, servicios y reportes.

Ambos actores se conectan al sistema mediante flechas etiquetadas `HTTPS (localhost)`.

### 2.3 Capa 1 — Presentación (extremo superior del sistema)

Título del bloque: **"CAPA DE PRESENTACIÓN"**

Contiene dos sub-bloques lado a lado:

**Sub-bloque izquierdo — Frontend público (cliente):**
- `Views/Home/Index.cshtml` — Landing page + formulario de reserva de 5 pasos
- `Views/Home/Confirmacion.cshtml` — Pantalla post-reserva con código C######
- `wwwroot/css/style.css` — Dark theme premium (variables CSS, responsive)
- `wwwroot/js/app.js` — Lógica frontend: AJAX, validaciones JS, UI interactiva
- Breakpoints responsive: 320px / 768px / 1024px / 1920px

**Sub-bloque derecho — Frontend administrativo:**
- `Views/Admin/Login.cshtml` — Autenticación del administrador
- `Views/Admin/Dashboard.cshtml` — Panel: métricas, tabla de citas, filtros, reportes
- `Views/Shared/_Layout.cshtml` — Plantilla base con navbar y footer compartidos

### 2.4 Capa 2 — Lógica de Negocio (bloque central)

Título del bloque: **"CAPA DE LÓGICA DE NEGOCIO — ASP.NET Core MVC 8.0"**

Dentro del bloque, dibujar:

**IIS Express (puerto 7001)** como elemento de entrada. Debajo, tres controladores en cajas separadas:

| Controlador | Rutas principales |
|---|---|
| `HomeController` | `GET /` · `POST /reservar` · `GET /confirmacion/{codigo}` · `GET /cancelar` |
| `AdminController` | `GET /admin/login` · `POST /admin/login` · `GET /admin/dashboard` · `PUT /admin/cita/{id}` · `POST /admin/logout` |
| `ApiController` | `GET /api/servicios` · `GET /api/horarios?barberoId=X&fecha=Y` · `GET /api/reportes` |

Debajo de los controladores, tres servicios (interfaces):

| Servicio | Responsabilidad principal |
|---|---|
| `IReservaService` | Validar disponibilidad, crear cita, cambiar estado, prevención de concurrencia |
| `IAuthService` | Autenticar admin, gestionar sesión ASP.NET Core (cookie HttpOnly/Secure) |
| `INotificacionService` | Simular envío de recordatorios WhatsApp (Console.WriteLine en dev) |

Flechas desde los controladores hacia los servicios con etiqueta `LINQ / EF Core`.

### 2.5 Capa 3 — Acceso a Datos (bloque inferior)

Título del bloque: **"CAPA DE ACCESO A DATOS — Entity Framework Core 8.0"**

Un elemento central: **`Data/CapponeDbContext.cs`** (hereda de `DbContext`).

Dentro, listar los 6 DbSets como nodos:

```
DbSet<Barbero>        → tabla Barberos
DbSet<Servicio>       → tabla Servicios
DbSet<HorarioBarbero> → tabla HorariosBarbero
DbSet<Cita>           → tabla Citas
DbSet<Pago>           → tabla Pagos
DbSet<Resenia>        → tabla Resenias
```

Flecha desde el DbContext hacia el motor de base de datos con etiqueta `SQL generado automáticamente`.

### 2.6 Base de Datos (extremo inferior)

Elemento: **PostgreSQL**

Datos de conexión (para etiquetar el nodo):
- Local: `Host=localhost;Database=LegacyBarberDB;Username=postgres`
- Producción: Railway PostgreSQL (variable `DATABASE_URL`)

### 2.7 Flujo principal de una reserva (para el diagrama de secuencia o la leyenda)

```
[Cliente] → POST /reservar (HomeController)
         → [ValidateAntiForgeryToken] seguridad CSRF
         → IReservaService.ValidarDisponibilidadAsync()
         → CapponeDbContext.Citas.AnyAsync(barbero, fecha, hora)
         → SQL Server LocalDB verifica UNIQUE constraint
         → CapponeDbContext.Citas.Add(nuevaCita)
         → SaveChangesAsync() → INSERT INTO Citas
         → HomeController retorna View("Confirmacion", cita)
         → [Cliente] ve código C######
```

### 2.8 Flujo AJAX de disponibilidad (para etiqueta en el diagrama)

```
[Cliente JS] → fetch("GET /api/horarios?barberoId=1&fecha=2026-06-01")
             → ApiController.GetHorarios()
             → IReservaService.ObtenerHorariosDisponiblesAsync()
             → DbContext consulta Citas (filtro barbero + fecha + estado ≠ cancelada)
             → Retorna JSON: ["09:00","09:30","10:30",...] (slots libres)
             → app.js pinta slots: verde (disponible) / gris (ocupado)
```

### 2.9 Patrones de diseño a indicar en el diagrama

| Patrón | Ubicación en el diagrama |
|---|---|
| **MVC** | Las 3 capas (Modelo=Data+Models, Vista=Views, Controlador=Controllers) |
| **Repository Pattern (implícito)** | EF Core actúa como repositorio genérico vía DbContext |
| **Code-First Migrations** | Flecha: `Clase C#` → `Add-Migration` → `Update-Database` → `Tabla SQL` |
| **Dependency Injection** | Los servicios se inyectan en constructores de controladores (Program.cs) |

### 2.10 Nota para Lucidchart

- Usar **colores oscuros** consistentes con el dark theme del sistema: fondo `#0a1628`, acentos en rojo `#c0392b`, texto `#f0ece0`.
- Separar las 3 capas con líneas horizontales gruesas y títulos en mayúsculas.
- Las flechas de flujo HTTP deben ser de color diferente (azul o blanco) a las flechas de datos SQL (naranja/dorado).
- El nodo LocalDB debe verse claramente separado de IIS Express para reforzar la separación de responsabilidades.

---

## 3. Prototipo — Stitch

> **Herramienta:** Stitch (prototipado de pantallas)
> **Criterio de diseño:** Dark theme premium, acentos en dorado (#d4af37), tipografía serif para títulos y sans-serif para UI. El prototipo replica fielmente el CSS existente en `style.css`.

### 3.1 Pantallas del prototipo

El prototipo cubre **7 pantallas** agrupadas en dos flujos: cliente y administrador.

---

#### PANTALLA 1 — Landing Page (Sitio Público)

**Ruta:** `/` (Home/Index)
**Actor:** Cliente

**Navbar (posición fija, fondo semitransparente oscuro):**
- Logo "LEGACY BARBER" en rojo serif (izquierda)
- Menú horizontal: Inicio · Servicios · Reservar · Admin (derecha)
- Botón CTA "Reservar Ahora" en dorado (extremo derecho)

**Hero Section (pantalla completa, fondo negro con gradiente dorado sutil):**
- Badge superior: "◆ BARBERÍA AYACUCHO"
- Título H1 serif en blanco: "El arte del corte" / *"perfectamente ejecutado"* (en dorado, cursiva)
- Subtítulo: "Reserva tu cita en minutos, 24/7 desde tu smartphone"
- Dos botones: "Reservar Ahora" (dorado relleno) + "Ver Servicios" (outline dorado)
- Estadísticas: "500+ Clientes · 5 Años · 4.9★ Calificación"
- Imagen placeholder derecha: rectángulo redondeado con ícono tijeras flotante

**Sección Servicios (fondo ligeramente diferente al hero):**
- Título centrado: "Nuestros **Servicios**"
- Grid 2×2 de cards de servicio:
  - Cada card: emoji grande + nombre + descripción breve + precio dorado + duración + botón "Seleccionar"
  - Cards: ✂️ Corte Clásico S/25 · 💈 Corte Moderno S/30 · 🪒 Arreglo de Barba S/20 · 👑 Combo Corte+Barba S/45

**Footer:**
- Logo + tagline + info de contacto (izquierda)
- Links: Inicio / Servicios / Reservar (centro)
- Horarios: Lun-Vie 9:00-19:30 / Sáb 9:00-17:00 (derecha)
- Franja inferior: copyright + "Libro de Reclamaciones" (Ley N.° 29571)

---

#### PANTALLA 2 — Formulario de Reserva — Paso 1: Servicio

**Ruta:** `/#reserva`
**Actor:** Cliente

**Indicador de pasos en la parte superior del formulario (5 círculos numerados conectados por línea):**
- Paso 1 activo (dorado): "Servicio"
- Pasos 2-5 inactivos (gris): "Barbero · Fecha · Hora · Datos"

**Contenido del paso 1:**
- Título: "¿Qué servicio deseas?"
- Grid 2×2 de opciones seleccionables:
  - Cada opción: emoji + nombre + duración (izquierda) + precio dorado (derecha)
  - Al seleccionar: borde dorado + fondo dorado semitransparente
- Botón "Siguiente →" (dorado, deshabilitado hasta selección)

---

#### PANTALLA 3 — Formulario de Reserva — Pasos 2 al 5 (vista combinada en Stitch)

**Paso 2 — Barbero:**
- Título: "¿Con quién deseas atenderte?"
- Grid 2 columnas con card de barbero:
  - Avatar emoji grande en círculo + nombre + especialidad
  - Estado seleccionado: borde dorado

**Paso 3 — Fecha:**
- Título: "Selecciona la fecha"
- Input de fecha tipo `<input type="date">` con valor mínimo = hoy
- Mensaje informativo: "Solo fechas disponibles a partir de hoy"

**Paso 4 — Hora:**
- Título: "Elige tu horario"
- Grid 4 columnas de botones de hora (09:00 → 19:30 en bloques de 30 min)
- Botones disponibles: borde blanco tenue, al hover borde dorado
- Botones seleccionados: fondo dorado semitransparente, texto dorado
- Botones ocupados: texto tachado, opacidad 30%, cursor no permitido

**Paso 5 — Datos del cliente:**
- Título: "Tus datos de contacto"
- Campo: Nombre completo (requerido)
- Campo: Teléfono (requerido, placeholder: "Ej: 987654321", 9 dígitos)
- Campo: Email (opcional)
- Botón "Confirmar Reserva" en dorado

---

#### PANTALLA 4 — Confirmación de Reserva

**Ruta:** `/confirmacion/{codigo}`
**Actor:** Cliente

**Contenido (centrado, sobre fondo oscuro):**
- Círculo dorado con ✓ grande
- Título: "¡Reserva Confirmada!"
- Subtítulo: "Te esperamos en Legacy Barber"
- Tarjeta resumen (borde sutil, fondo ligeramente más claro):
  - Fila: Código de reserva → **C######** (en dorado)
  - Fila: Servicio → Corte Moderno
  - Fila: Barbero → Miguel Torres
  - Fila: Fecha → 1 Jun 2026
  - Fila: Hora → 14:00
  - Fila: Precio → S/30
  - Fila: Cliente → Luis Flores
- Nota informativa: "Recibirás un recordatorio por WhatsApp 24 horas antes"
- Botón: "Hacer otra reserva" (outline dorado)

---

#### PANTALLA 5 — Admin Login

**Ruta:** `/admin/login`
**Actor:** Administrador

**Diseño centrado en pantalla completa (fondo oscuro con gradiente dorado muy sutil):**
- Logo LEGACY BARBER en rojo grande
- Subtítulo: "PANEL ADMINISTRATIVO"
- Card de login (borde sutil, fondo carta oscuro):
  - Título: "Iniciar Sesión"
  - Hint: "Solo personal autorizado"
  - Campo: Usuario
  - Campo: Contraseña (tipo password)
  - Mensaje de error (rojo, oculto por defecto): "Credenciales inválidas"
  - Botón: "Ingresar" (dorado, ancho completo)

---

#### PANTALLA 6 — Admin Dashboard — Pestaña Citas

**Ruta:** `/admin/dashboard`
**Actor:** Administrador (autenticado)

**Navbar admin (fijo, negro):**
- Logo LEGACY BARBER admin izquierda
- Derecha: "Administrador" + botón "Cerrar Sesión"

**Tabs horizontales:**
- 📊 Dashboard · 📅 Citas · 💼 Servicios · 📈 Reportes
- Tab activo: fondo dorado semitransparente, borde dorado

**Contenido pestaña Dashboard (cuando activa):**
- Grid 4 columnas de tarjetas métricas:
  - "Citas Hoy" → número grande blanco
  - "Ingresos Hoy" → S/XXX en blanco
  - "Tasa Ocupación" → XX% en blanco
  - "Citas Pendientes" → número en amarillo
  - Cada tarjeta con línea dorada en la parte inferior
- Gráfico de barras semanal (CSS puro): 6 columnas Lun-Sáb con barras doradas proporcionales

**Contenido pestaña Citas (cuando activa):**
- Barra de filtros: campo Fecha + selector Barbero + selector Estado + botón "Limpiar"
- Tabla de citas (scroll horizontal en móvil):

| Cliente | Servicio | Barbero | Fecha | Hora | Estado | Precio | Acciones |
|---|---|---|---|---|---|---|---|
| Juan Huamán | Corte Clásico | Carlos López | 23 May 2026 | 10:00 | 🟡 Pendiente | S/25 | [Confirmar] [✓] [Cancelar] |
| Pedro Quispe | Combo C+B | Miguel Torres | 23 May 2026 | 11:30 | 🟢 Confirmada | S/45 | [✓] [Cancelar] |
| Marco García | Arreglo Barba | Carlos López | 22 May 2026 | 09:00 | ⬛ Completada | S/20 | — |

- Badges de estado: color de fondo semitransparente (amarillo/verde/rojo/gris) con borde
- Botones de acción: pequeños, "Confirmar" (verde), "✓" (gris), "Cancelar" (rojo)

---

#### PANTALLA 7 — Admin Dashboard — Pestaña Servicios

**Ruta:** `/admin/dashboard` (tab Servicios activo)
**Actor:** Administrador

**Contenido:**
- Título de sección: "Gestión de Catálogo"
- Grid de cards de servicios (auto-fill, mínimo 280px):
  - Card Corte Clásico ✂️:
    - Campo editable: Precio (S/) → input numérico, valor actual 25
    - Campo editable: Duración (min) → input numérico, valor actual 30
    - Botón "💾 Guardar Cambios" (dorado, ancho completo)
  - Card Corte Moderno 💈 (mismo layout)
  - Card Arreglo de Barba 🪒 (mismo layout)
  - Card Combo Corte+Barba 👑 (mismo layout)
- Toast de confirmación (esquina inferior derecha): "✓ Corte Clásico actualizado" (borde verde)

---

### 3.2 Flujo de navegación (para Stitch — conexiones entre pantallas)

```
FLUJO CLIENTE:
Pantalla 1 (Landing) ──[click "Reservar Ahora"]──→ Pantalla 2 (Paso 1)
Pantalla 2 (Paso 1)  ──[Siguiente]──────────────→ Pantalla 3 (Pasos 2-5)
Pantalla 3 (Paso 5)  ──[Confirmar Reserva]──────→ Pantalla 4 (Confirmación)
Pantalla 4           ──[Hacer otra reserva]─────→ Pantalla 2 (Paso 1)

FLUJO ADMIN:
Pantalla 1 (Landing) ──[link "Admin"]───────────→ Pantalla 5 (Login)
Pantalla 5 (Login)   ──[Ingresar OK]────────────→ Pantalla 6 (Dashboard/Citas)
Pantalla 6           ──[tab Servicios]───────────→ Pantalla 7 (Dashboard/Servicios)
Pantalla 6/7         ──[Cerrar Sesión]────────────→ Pantalla 5 (Login)
```

### 3.3 Paleta de colores para Stitch

| Token | Valor HEX | Uso |
|---|---|---|
| `--bg-base` | `#0f0f0f` | Fondo de página |
| `--bg-card` | `#1a1a1a` | Fondo de cards y paneles |
| `--red` | `#c0392b` | Acentos, CTAs, precios |
| `--red-dark` | `#96281b` | Hover de botones rojos |
| `--red-muted` | `rgba(192,57,43,0.12)` | Fondo de elementos seleccionados |
| `--text-primary` | `#f0ece0` | Texto principal |
| `--text-secondary` | `#9a9080` | Texto secundario |
| `--text-muted` | `#5a5448` | Labels, hints |
| `--status-pending` | `#f59e0b` | Badge Pendiente |
| `--status-confirmed` | `#10b981` | Badge Confirmada |
| `--status-cancelled` | `#ef4444` | Badge Cancelada |
| `--status-done` | `#6b7280` | Badge Completada |

### 3.4 Tipografía para Stitch

| Rol | Fuente | Peso |
|---|---|---|
| Títulos y logo | Playfair Display | 700 / 900 |
| Subtítulos y cuerpo literario | Cormorant Garamond | 300 / 400 |
| UI, labels, botones, datos | Outfit | 400 / 500 / 600 |

---

*Legacy Barber — Fase de Diseño v1.0 | Metodología Scrum + SDD*
*IS-487 Gestión de Riesgos TI y Seguridad | UNSCH | Mayo 2026*


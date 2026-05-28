# FASE DE ANÁLISIS — CapponeSistema
## Sistema Web de Reservas para Barbería Cappone

**Metodología:** Scrum + Specification Driven Development (SDD)

| Campo | Detalle |
|---|---|
| **Curso** | IS-487 — Gestión de Riesgos TI y Seguridad |
| **Docente** | Ing. Richard Zapata Casaverde |
| **Institución** | Universidad Nacional de San Cristóbal de Huamanga |
| **Stack Tecnológico** | ASP.NET Core MVC 8.0 \| EF Core 8.0 \| SQL Server LocalDB |
| **Tipo de Sistema** | Aplicación Web Monolítica (NO es SaaS multi-tenant) |
| **Versión** | 4.0 — Análisis Completo con Casos de Uso |
| **Fecha** | Mayo 2026 |

---

## Tabla de Contenidos

1. [Introducción](#1-introducción)
2. [Planteamiento del Problema](#2-planteamiento-del-problema)
3. [Requerimientos del Sistema](#3-requerimientos-del-sistema)
4. [Análisis de Casos de Uso](#4-análisis-de-casos-de-uso)
5. [Especificaciones SDD](#5-especificaciones-sdd)
6. [Product Backlog — Scrum](#6-product-backlog--scrum)
7. [Definition of Ready y Definition of Done](#7-definition-of-ready-dor-y-definition-of-done-dod)
8. [Riesgos Identificados](#8-riesgos-identificados-y-plan-de-mitigación)
9. [Matriz de Trazabilidad](#9-matriz-de-trazabilidad)
10. [Cronograma de Sprints](#10-cronograma-de-sprints)
11. [Glosario](#11-glosario)

---

## 1. Introducción

### 1.1 Contexto del Proyecto

La Barbería Cappone, ubicada en Jr. 28 de enero, Ayacucho, Perú, opera actualmente bajo un esquema de gestión manual utilizando agendas de papel y coordinación vía WhatsApp. Este modelo genera pérdidas económicas por inasistencias (no-shows), desorganización operativa entre barberos e insatisfacción del cliente por largas esperas.

En el contexto de Ayacucho, donde el 77 % de los peruanos posee smartphone y el mercado de cuidado personal masculino crece 5 % anual, la digitalización representa una oportunidad competitiva. El presente documento describe la Fase de Análisis de **CapponeSistema**, una aplicación web monolítica de propósito específico desarrollada con ASP.NET Core MVC 8.0, Entity Framework Core 8.0 y SQL Server LocalDB.

### 1.2 Alcance del MVP

El Producto Mínimo Viable (MVP) comprende las siguientes capacidades:

- Reservas 24/7 con validación de disponibilidad en tiempo real
- Panel administrativo con métricas de gestión
- Recordatorios vía WhatsApp (simulado en consola)
- Pagos mediante Yape o efectivo
- Sistema de reseñas post-servicio
- Gestión del catálogo de servicios

**Exclusiones explícitas del alcance:**

- No es SaaS multi-tenant (único negocio, único tenant)
- No integración con SUNAT ni facturación electrónica
- No pasarelas de pago bancarias (solo Yape/efectivo)
- No aplicación móvil nativa (web responsive)

### 1.3 Metodología: Scrum + SDD

#### Scrum

Se adopta Scrum con sprints de 2 semanas, backlog priorizado por valor de negocio y reuniones diarias de sincronización. El equipo está compuesto por un único desarrollador (estudiante) que actúa simultáneamente como Product Owner, Scrum Master y Development Team.

#### Specification Driven Development (SDD)

Cada funcionalidad se define mediante especificaciones formales **antes** de la implementación. Los artefactos SDD incluyen:

- **Given-When-Then:** escenarios de comportamiento en lenguaje natural
- **Contratos de interfaz:** firmas de métodos y DTOs en C#
- **Invariantes de negocio:** reglas que deben cumplirse siempre (INV-XX)
- **Criterios de aceptación:** condiciones medibles de finalización

---

## 2. Planteamiento del Problema

### 2.1 Situación Actual

La Barbería Cappone enfrenta los siguientes problemas derivados de la gestión 100 % manual:

- **Pérdida de ingresos:** la ausencia de recordatorios automáticos genera una tasa de inasistencias (no-shows) que puede costar cientos de soles al año.
- **Desorganización operativa:** barberos con tiempos muertos mientras otros están saturados por falta de un calendario compartido.
- **Insatisfacción del cliente:** largas esperas y dificultad para conocer horarios disponibles en tiempo real.
- **Riesgo de pérdida de información:** anotaciones en papel propensas a ser ilegibles o extraviadas.

### 2.2 Flujo Actual vs. Flujo Propuesto

| Flujo Actual (Manual) | Flujo Propuesto (CapponeSistema) |
|---|---|
| El cliente llama o escribe por WhatsApp para preguntar disponibilidad. | El cliente ingresa al sistema web desde su smartphone y consulta horarios en tiempo real. |
| El dueño revisa la agenda física (riesgo de error o solapamiento). | El sistema valida disponibilidad automáticamente y bloquea el horario al confirmar. |
| El barbero anota la cita en papel. No hay recordatorio al cliente. | El sistema envía confirmación inmediata y recordatorio por WhatsApp 24 h antes. |
| El cliente olvida la cita: el barbero pierde el turno y el ingreso. | El cliente paga por Yape o en local; el sistema registra el pago automáticamente. |
| No hay métricas de rendimiento ni reportes de ingresos. | El administrador visualiza reportes de ingresos, ocupación y satisfacción. |

---

## 3. Requerimientos del Sistema

### 3.1 Requerimientos Funcionales

| Código | Requerimiento Funcional |
|---|---|
| **RF-01** | El sistema debe permitir al cliente registrarse e ingresar sus datos personales (nombre, teléfono, e-mail) para gestionar sus reservas. |
| **RF-02** | El sistema debe permitir al cliente reservar una cita seleccionando servicio, barbero, fecha y hora de manera guiada (formulario paso a paso). |
| **RF-03** | El sistema debe mostrar la disponibilidad de horarios en tiempo real (vía AJAX) para evitar la duplicidad de reservas. |
| **RF-04** | El sistema debe enviar recordatorios automáticos vía WhatsApp/SMS simulado 24 horas antes de la cita. |
| **RF-05** | El sistema aceptará pagos por Yape (mostrando QR) y en efectivo. El cliente envía el comprobante de Yape por WhatsApp y el admin lo registra en el sistema. |
| **RF-06** | El sistema debe permitir al administrador gestionar el catálogo de servicios: crear, editar precio/duración y activar/desactivar servicios. |
| **RF-07** | El sistema debe permitir al administrador visualizar la agenda diaria con filtros por barbero, fecha y estado de la cita. |
| **RF-08** | El sistema debe permitir al administrador cambiar el estado de una cita (pendiente → confirmada → completada) y cancelar citas. |
| **RF-09** | El sistema debe generar reportes de gestión: ingresos por barbero, servicios más solicitados y tasa de ocupación semanal. |
| **RF-10** | El sistema debe permitir al cliente calificar el servicio (1-5 estrellas) y dejar un comentario, vinculado a la cita completada. |+ 

### 3.2 Requerimientos No Funcionales

| Código | Atributo | Descripción |
|---|---|---|
| **RNF-01** | Rendimiento | El tiempo de carga de la página de inicio debe ser menor a 2 segundos. |
| **RNF-02** | Seguridad | Uso de Anti-Forgery Token en formularios, sesiones HttpOnly/Secure y restricción UNIQUE en BD para evitar reservas duplicadas. |
| **RNF-03** | Usabilidad | La interfaz debe ser responsive (320 px, 768 px, 1024 px, 1920 px) y operable sin capacitación técnica. |
| **RNF-04** | Disponibilidad | El sistema debe garantizar un uptime del 99,9 % para permitir reservas 24/7. |
| **RNF-05** | Cumplimiento Legal | Debe incluir un enlace visible al Libro de Reclamaciones virtual conforme a la Ley peruana N.° 29571. |

---

## 4. Análisis de Casos de Uso

### 4.1 Identificación de Actores

| Actor | Descripción |
|---|---|
| **Cliente** | Usuario final (18-45 años) que busca, reserva y paga servicios de barbería mediante el sistema web desde su smartphone. |
| **Administrador (Dueño)** | Responsable de la gestión estratégica del negocio: configura el catálogo, gestiona citas, visualiza reportes y registra pagos. |
| **Barbero** | Especialista técnico que consulta su agenda diaria y ejecuta el servicio reservado por el cliente. |
| **Sistema de Notificación** | Actor externo (WhatsApp API simulada) que envía recordatorios automáticos al cliente antes de la cita. |
| **Pasarela de Pagos (Yape)** | Actor externo que procesa pagos digitales y genera el comprobante QR que el cliente presenta al administrador. |

### 4.2 Diagrama de Casos de Uso — Descripción por Módulos

#### Módulo 1: Reservas
- **Cliente** → UC-01: Consultar disponibilidad de horarios
- **Cliente** → UC-02: Agendar cita *(incluye: UC-01)*
- **Cliente** → UC-03: Cancelar o reprogramar cita
- **Sistema** → UC-04: Enviar recordatorio automático *(extiende: UC-02)*

#### Módulo 2: Pagos
- **Cliente** → UC-05: Realizar pago por Yape *(incluye: Pasarela de Pagos)*
- **Administrador** → UC-06: Registrar pago en efectivo
- **Administrador** → UC-07: Iniciar sesión en el panel

#### Módulo 3: Gestión Operativa
- **Barbero / Administrador** → UC-08: Gestionar estado de citas (confirmar, completar, cancelar)
- **Administrador** → UC-09: Gestionar catálogo de servicios
- **Administrador** → UC-10: Generar reportes de gestión

#### Módulo 4: Analítica y Fidelización
- **Cliente** → UC-11: Calificar servicio y dejar reseña

### 4.3 Especificación Detallada de Casos de Uso

---

#### UC-01 — Consultar Disponibilidad de Horarios

| Campo | Detalle |
|---|---|
| **Actor(es)** | Cliente (principal), Sistema (secundario) |
| **Precondición** | El cliente ha ingresado al sistema web. Existe al menos un barbero activo y un servicio activo en el catálogo. |
| **Flujo Normal** | 1. El cliente selecciona un servicio del catálogo.<br>2. El sistema carga la lista de barberos activos que ofrecen ese servicio.<br>3. El cliente selecciona un barbero y una fecha.<br>4. El sistema consulta `GET /api/horarios?barberoId=X&fecha=Y` los horarios disponibles, excluyendo los bloqueados.<br>5. El sistema muestra visualmente los slots disponibles (verde) y ocupados (gris).<br>6. El cliente selecciona un horario y procede a reservar. |
| **Flujo Alternativo** | **4a.** No hay horarios disponibles: el sistema muestra *"No hay horarios disponibles para esta fecha."* El cliente elige otra fecha.<br>**3a.** El barbero no atiende ese día: el sistema muestra *"El barbero no atiende ese día de la semana."* |
| **Postcondición** | El cliente conoce los horarios disponibles y puede proceder a UC-02. |

---

#### UC-02 — Agendar Cita

| Campo | Detalle |
|---|---|
| **Actor(es)** | Cliente (principal), Sistema (secundario) |
| **Precondición** | El cliente completó UC-01 y seleccionó un horario disponible. El servicio y el barbero están activos. |
| **Flujo Normal** | 1. El cliente ingresa sus datos: nombre completo, teléfono (9 dígitos) y e-mail (opcional).<br>2. El sistema valida los datos en tiempo real (JS cliente + Data Annotations servidor).<br>3. El cliente presiona *"Confirmar Reserva"*.<br>4. El sistema verifica nuevamente la disponibilidad (prevención de concurrencia).<br>5. El sistema crea la cita en estado `pendiente` y genera un código `C######`.<br>6. El sistema bloquea el horario en la agenda del barbero.<br>7. El sistema muestra la pantalla de confirmación con: código, servicio, barbero, fecha, hora y precio.<br>8. El sistema simula envío de confirmación por WhatsApp. |
| **Flujo Alternativo** | **4a.** Concurrencia: horario tomado por otro cliente → `DbUpdateException` capturada → *"Lo sentimos, ese horario ya fue reservado."* → cliente regresa a UC-01.<br>**2a.** Teléfono con menos de 9 dígitos → *"El teléfono debe contener exactamente 9 dígitos."*<br>**2b.** Fecha pasada → *"La fecha no puede ser anterior a hoy."* |
| **Postcondición** | Cita registrada en BD en estado `pendiente`. Horario bloqueado. Cliente tiene su código de reserva. |

---

#### UC-03 — Cancelar o Reprogramar Cita

| Campo | Detalle |
|---|---|
| **Actor(es)** | Cliente (principal), Administrador (alternativo), Sistema (secundario) |
| **Precondición** | El cliente dispone del código de reserva. La cita está en estado `pendiente` o `confirmada`. |
| **Flujo Normal** | 1. El cliente ingresa su código de reserva.<br>2. El sistema localiza la cita y muestra sus detalles.<br>3. El cliente selecciona *"Cancelar cita"*.<br>4. El sistema solicita confirmación.<br>5. El cliente confirma la cancelación.<br>6. El sistema actualiza el estado a `cancelada`.<br>7. El sistema libera el horario del barbero.<br>8. El sistema muestra confirmación de cancelación. |
| **Flujo Alternativo** | **2a.** Código no existe → *"Código de reserva no encontrado."*<br>**3a.** El cliente elige *"Reprogramar"* → regresa a UC-01 → al confirmar, cancela la anterior y crea una nueva.<br>**6a.** Cita en estado `completada` → *"No se puede cancelar una cita completada."* |
| **Postcondición** | Cita en estado `cancelada`. Horario liberado para nuevas reservas. |

---

#### UC-04 — Enviar Recordatorio Automático (Sistema)

| Campo | Detalle |
|---|---|
| **Actor(es)** | Sistema (principal), Servicio de Notificación WhatsApp (externo) |
| **Precondición** | Existen citas en estado `confirmada` cuya fecha es al día siguiente (T-24h). |
| **Flujo Normal** | 1. El sistema ejecuta un proceso periódico (background job).<br>2. Consulta citas confirmadas para mañana.<br>3. Construye el mensaje: *"Hola [Nombre], le recordamos su cita mañana [fecha] a las [hora] con [barbero]. Código: [C######]."*<br>4. Llama al servicio de notificación (simulado: `Console.WriteLine` en depuración).<br>5. Registra el recordatorio como enviado en el log. |
| **Flujo Alternativo** | **4a.** Servicio no disponible: registra error en log y reintenta en el siguiente ciclo.<br>**2a.** No hay citas para mañana: el proceso termina sin acción. |
| **Postcondición** | Los clientes con cita confirmada para mañana reciben su recordatorio. |

---

#### UC-05 — Realizar Pago por Yape

| Campo | Detalle |
|---|---|
| **Actor(es)** | Cliente (principal), Administrador (secundario), Pasarela Yape (externo) |
| **Precondición** | La cita está en estado `confirmada`. El cliente tiene la app Yape instalada. |
| **Flujo Normal** | 1. El sistema muestra el código QR de Yape y el monto exacto del servicio.<br>2. El cliente escanea el QR y realiza la transferencia desde su app.<br>3. El cliente captura el comprobante de pago.<br>4. El cliente envía la captura al WhatsApp del negocio.<br>5. El administrador accede al panel de pagos y busca la cita por código.<br>6. El administrador registra el pago: método `Yape`, monto confirmado.<br>7. El sistema valida que el monto coincida con el precio del servicio (INV-10).<br>8. El sistema actualiza el registro de pago. |
| **Flujo Alternativo** | **7a.** Monto incorrecto → *"El monto no coincide con el precio del servicio."* → administrador corrige o contacta al cliente.<br>**2a.** Cliente sin Yape → selecciona *"Pagar en efectivo"* → se activa UC-06. |
| **Postcondición** | Pago registrado en tabla PAGOS vinculado a la cita. |

---

#### UC-06 — Registrar Pago en Efectivo

| Campo | Detalle |
|---|---|
| **Actor(es)** | Administrador (principal) |
| **Precondición** | El cliente asistió al local. La cita está en estado `confirmada` o `completada`. El administrador está autenticado. |
| **Flujo Normal** | 1. El administrador accede al listado de citas del día.<br>2. Selecciona la cita del cliente presente.<br>3. Selecciona *"Registrar pago en efectivo"*.<br>4. El sistema muestra el monto esperado según el servicio.<br>5. El administrador confirma el monto recibido.<br>6. El sistema registra el pago con método `Efectivo` y genera comprobante preliminar.<br>7. El sistema actualiza el estado de la cita a `completada`. |
| **Flujo Alternativo** | **5a.** Cliente sin monto exacto → administrador puede registrar pago parcial y anotar la deuda en observaciones.<br>**2a.** Cita no aparece en el listado → administrador busca por código o nombre. |
| **Postcondición** | Pago registrado. Comprobante generado y disponible para el cliente. |

---

#### UC-07 — Iniciar Sesión (Administrador)

| Campo | Detalle |
|---|---|
| **Actor(es)** | Administrador (principal) |
| **Precondición** | El administrador conoce sus credenciales. El sistema está disponible. |
| **Flujo Normal** | 1. El administrador accede a `/admin/login`.<br>2. Ingresa usuario y contraseña.<br>3. Presiona *"Ingresar"*.<br>4. El sistema llama a `IAuthService.AutenticarAsync(usuario, password)`.<br>5. El servicio valida las credenciales.<br>6. El sistema crea una sesión ASP.NET Core con cookie HttpOnly y Secure.<br>7. Redirige a `/admin/dashboard`.<br>8. Muestra: *"Bienvenido, Administrador"*. |
| **Flujo Alternativo** | **5a.** Credenciales incorrectas → *"Credenciales inválidas."* → no se crea sesión → permanece en `/admin/login`.<br>**Acceso no autorizado:** cualquier intento de acceder a `/admin/*` sin sesión redirige automáticamente a `/admin/login`. |
| **Postcondición** | El administrador tiene sesión activa y acceso completo al panel. |

---

#### UC-08 — Gestionar Estado de Citas

| Campo | Detalle |
|---|---|
| **Actor(es)** | Administrador (principal) |
| **Precondición** | El administrador está autenticado. Existe al menos una cita en el sistema. |
| **Flujo Normal** | 1. El administrador accede al Dashboard y visualiza la tabla de citas con filtros por fecha, barbero y estado.<br>2. Localiza la cita a gestionar.<br>3. Selecciona la acción:<br>— *Confirmar:* `pendiente` → `confirmada`<br>— *Completar:* `confirmada` → `completada`<br>— *Cancelar:* `pendiente` o `confirmada` → `cancelada`<br>4. El sistema valida la transición de estado (INV-07, INV-08, INV-09).<br>5. El sistema persiste el nuevo estado en la BD.<br>6. El sistema actualiza la UI sin recargar la página. |
| **Flujo Alternativo** | **4a.** Cancelar cita `completada` → *"No se puede cancelar una cita completada."*<br>**4b.** Completar desde `pendiente` → transición directa permitida si el negocio lo requiere. |
| **Postcondición** | Estado actualizado en BD. Si se cancela, el horario del barbero queda liberado. |

---

#### UC-09 — Gestionar Catálogo de Servicios

| Campo | Detalle |
|---|---|
| **Actor(es)** | Administrador (principal) |
| **Precondición** | El administrador está autenticado en el panel. |
| **Flujo Normal** | 1. El administrador accede a la sección *"Servicios"* del panel.<br>2. El sistema muestra la lista con: nombre, precio, duración y estado (activo/inactivo).<br>3. El administrador selecciona un servicio para editar.<br>4. El sistema muestra el formulario con los valores actuales.<br>5. El administrador modifica precio, duración o descripción y guarda.<br>6. El sistema valida los datos (precio > 0, duración > 0).<br>7. El sistema persiste los cambios y actualiza la lista.<br>8. Para activar/desactivar: el administrador cambia el toggle de estado. |
| **Flujo Alternativo** | **6a.** Precio ≤ 0 → *"El precio debe ser mayor a cero."*<br>**8a.** Desactivar servicio con citas pendientes → alerta de confirmación → si confirma, se desactiva pero las citas existentes se mantienen. |
| **Postcondición** | Cambios guardados en BD. Servicios inactivos no aparecen en el formulario público de reservas. |

---

#### UC-10 — Generar Reportes de Gestión

| Campo | Detalle |
|---|---|
| **Actor(es)** | Administrador (principal) |
| **Precondición** | El administrador está autenticado. Existen citas completadas en el sistema. |
| **Flujo Normal** | 1. El administrador accede al módulo de Reportes (`/reportes`).<br>2. Selecciona el tipo de reporte: ingresos por barbero / popularidad de servicios / métricas del dashboard.<br>3. Aplica filtros de rango de fechas (opcional).<br>4. El sistema ejecuta las vistas SQL (`v_ingresos_barbero`, `v_popularidad_servicios`) contra la BD.<br>5. El sistema muestra la tabla o gráfico de barras CSS con los resultados.<br>6. El administrador puede imprimir el reporte. |
| **Flujo Alternativo** | **4a.** Sin datos en el rango seleccionado → *"No hay datos para el período seleccionado."*<br>**5a.** El administrador solicita exportar → el sistema genera tabla HTML con estilo de impresión. |
| **Postcondición** | El administrador visualiza métricas de rendimiento del negocio y puede tomar decisiones basadas en datos. |

---

#### UC-11 — Calificar Servicio y Dejar Reseña

| Campo | Detalle |
|---|---|
| **Actor(es)** | Cliente (principal) |
| **Precondición** | La cita está en estado `completada`. El cliente posee el código de reserva. La cita no tiene reseña previa (INV-15). |
| **Flujo Normal** | 1. El cliente accede al enlace de reseña o ingresa su código.<br>2. El sistema verifica que la cita esté `completada` y sin reseña previa.<br>3. El cliente selecciona su calificación (1 a 5 estrellas).<br>4. El cliente escribe un comentario (opcional, máx. 500 caracteres).<br>5. El cliente presiona *"Enviar reseña"*.<br>6. El sistema valida la calificación (INV-14: entre 1 y 5).<br>7. El sistema crea la reseña vinculada a la cita y al barbero.<br>8. El sistema recalcula el promedio de calificación del barbero.<br>9. Muestra: *"¡Gracias por tu reseña! Tu opinión nos ayuda a mejorar."* |
| **Flujo Alternativo** | **2a.** Cita no `completada` → *"Solo puede reseñar citas completadas."*<br>**2b.** Reseña ya existente → *"Ya enviaste una reseña para esta cita."*<br>**6a.** Calificación fuera de rango → *"La calificación debe estar entre 1 y 5 estrellas."* |
| **Postcondición** | Reseña registrada (1:1 con la cita). Calificación promedio del barbero actualizada. |

---

## 5. Especificaciones SDD

### 5.1 Invariantes de Negocio Globales

| ID | Invariante | Descripción |
|---|---|---|
| **INV-01** | Unicidad de reserva | La combinación `(barbero_id, fecha, hora_inicio)` es UNIQUE en la BD. No pueden existir dos citas para el mismo barbero a la misma hora. |
| **INV-02** | Fecha futura | La fecha de reserva debe ser mayor o igual a la fecha actual del sistema. |
| **INV-03** | Teléfono válido | El teléfono del cliente debe contener exactamente 9 dígitos numéricos (regex: `^\d{9}$`). |
| **INV-04** | Servicio activo | Solo se pueden reservar servicios con campo `Activo = 1` en la BD. |
| **INV-05** | Barbero activo | Solo se pueden reservar citas con barberos que tengan campo `Activo = 1`. |
| **INV-06** | Horario del barbero | La hora de reserva debe estar dentro del horario configurado para el barbero en ese día de la semana. |
| **INV-07** | Autorización de cambio de estado | Solo el administrador autenticado puede cambiar el estado de una cita. |
| **INV-08** | Estado completada irreversible | Una cita en estado `completada` no puede ser cambiada a `cancelada`. |
| **INV-09** | Liberación de horario | Al cancelar una cita, el horario del barbero queda inmediatamente disponible para nuevas reservas. |
| **INV-10** | Monto de pago exacto | El monto registrado en un pago debe ser igual al precio del servicio de la cita. |
| **INV-11** | Estado para pago | Solo se puede registrar un pago para citas en estado `confirmada` o `completada`. |
| **INV-12** | Pago único por cita | Una cita tiene como máximo un registro de pago (relación 1:1 entre CITAS y PAGOS). |
| **INV-13** | Reseña solo de completadas | Solo se puede dejar reseña para citas en estado `completada`. |
| **INV-14** | Rango de calificación | La calificación debe estar entre 1 y 5 (inclusive). |
| **INV-15** | Reseña única por cita | Una cita tiene como máximo una reseña (relación 1:1 entre CITAS y RESENIAS). |

### 5.2 Contratos de Interfaz (C#)

#### IReservaService

```csharp
public interface IReservaService
{
    Task<Result<Cita>> CrearReservaAsync(ReservaRequest request);
    Task<bool> ValidarDisponibilidadAsync(int barberoId, DateTime fecha, TimeSpan hora);
    Task<IEnumerable<TimeSpan>> ObtenerHorariosDisponiblesAsync(int barberoId, DateTime fecha, int duracionMin);
    Task<Result> CambiarEstadoAsync(int citaId, EstadoCita nuevoEstado);
}
```

#### IAuthService

```csharp
public interface IAuthService
{
    Task<bool> AutenticarAsync(string usuario, string password);
    void CerrarSesion(HttpContext context);
    bool EstaAutenticado(HttpContext context);
}
```

#### ReservaRequest (DTO)

```csharp
public class ReservaRequest
{
    [Required] public int ServicioId { get; set; }
    [Required] public int BarberoId { get; set; }
    [Required] public DateTime Fecha { get; set; }
    [Required] public TimeSpan Hora { get; set; }
    [Required, StringLength(100)] public string NombreCliente { get; set; }
    [Required, RegularExpression(@"^\d{9}$")] public string Telefono { get; set; }
    [EmailAddress] public string? Email { get; set; }
}
```

---

## 6. Product Backlog — Scrum

### Sprint 1 — Fundamentos y Persistencia (Semanas 1-2)

> **Objetivo:** Establecer la arquitectura de capas y la base de datos con seed data.

| ID | Historia de Usuario | Pts | Prioridad | Criterio SDD |
|---|---|:---:|:---:|---|
| US-001 | Crear solución .NET 8 con arquitectura de 4 capas (Domain/Application/Infrastructure/Web) | 5 | Alta | Estructura de carpetas y referencias entre proyectos validada |
| US-002 | Configurar EF Core 8 con SQL Server LocalDB y DbContext | 5 | Alta | Connection string, DbContext, migraciones verificadas |
| US-003 | Definir entidades de dominio: Cliente, Barbero, Servicio, Cita, Pago, Resenia, HorarioBarbero | 3 | Alta | Entidades con Data Annotations y relaciones FK correctas |
| US-004 | Crear migración inicial y seed data (4 servicios, 2 barberos demo) | 3 | Alta | Update-Database exitoso; datos visibles en LocalDB |

### Sprint 2 — Frontend Público (Semanas 3-4)

> **Objetivo:** Landing page responsive y formulario de reserva paso a paso.

| ID | Historia de Usuario | Pts | Prioridad | Criterio SDD |
|---|---|:---:|:---:|---|
| US-005 | Crear layout base con dark theme y variables CSS | 3 | Alta | `_Layout.cshtml` renderiza en 320 px, 768 px, 1024 px y 1920 px |
| US-006 | Implementar landing page: hero + catálogo de servicios con cards | 3 | Alta | Cards con emoji, precio y duración visibles correctamente |
| US-007 | Implementar formulario de reserva de 5 pasos: servicio→barbero→fecha→hora→datos | 8 | Alta | Formulario completo sin errores JS; todos los pasos navegables |
| US-008 | Implementar validaciones del lado cliente (JS): teléfono 9 dígitos, fecha >= hoy | 3 | Alta | Validaciones visuales en tiempo real antes del envío |

### Sprint 3 — Lógica de Reservas (Semanas 5-6)

> **Objetivo:** Backend de reservas con validaciones de negocio y prevención de concurrencia.

| ID | Historia de Usuario | Pts | Prioridad | Criterio SDD |
|---|---|:---:|:---:|---|
| US-009 | Implementar `IReservaService` con lógica de disponibilidad y creación de cita | 5 | Alta | Pruebas unitarias NUnit pasan; INV-01 a INV-06 validadas |
| US-010 | Implementar repositorio de citas con restricción UNIQUE (barbero, fecha, hora) | 3 | Alta | `DbUpdateException` capturada correctamente en prueba de concurrencia |
| US-011 | Crear `HomeController`: GET `/`, POST `/reservar`, GET `/confirmacion/{codigo}` | 5 | Alta | Flujo completo de reserva end-to-end funciona en localhost:7001 |
| US-012 | Implementar API de disponibilidad vía AJAX: `GET /api/horarios?barberoId=X&fecha=Y` | 3 | Alta | Respuesta JSON con slots; UI muestra slots en verde/gris |
| US-013 | Integrar Anti-Forgery Token en todos los formularios POST | 2 | Media | `[ValidateAntiForgeryToken]` activo; token generado en todas las vistas |

### Sprint 4 — Panel Administrativo (Semanas 7-8)

> **Objetivo:** Login seguro, dashboard con métricas y gestión de citas.

| ID | Historia de Usuario | Pts | Prioridad | Criterio SDD |
|---|---|:---:|:---:|---|
| US-014 | Implementar login con ASP.NET Core Session, cookie HttpOnly y Secure | 3 | Alta | Solo admin autenticado accede a `/admin/*`; redirección automática |
| US-015 | Crear dashboard con métricas: citas hoy, ingresos hoy, tasa ocupación, citas pendientes | 5 | Alta | Métricas calculadas desde BD real; no hardcodeadas |
| US-016 | Implementar tabla de citas con filtros por fecha, barbero y estado | 5 | Alta | Filtros funcionan sin recargar página (AJAX); ordenamiento correcto |
| US-017 | Implementar cambio de estado de citas: confirmar, completar, cancelar | 3 | Alta | Transiciones validadas; INV-07, INV-08, INV-09 cumplidas |
| US-018 | Implementar gestión de catálogo de servicios (editar precio/duración, activar/desactivar) | 3 | Media | Cambios persisten en BD; servicios inactivos no aparecen en formulario público |

### Sprint 5 — Reportes y Métricas (Semanas 9-10)

> **Objetivo:** Visualización de datos de negocio para toma de decisiones.

| ID | Historia de Usuario | Pts | Prioridad | Criterio SDD |
|---|---|:---:|:---:|---|
| US-019 | Crear vistas SQL: `v_ingresos_barbero`, `v_popularidad_servicios`, `v_agenda` | 3 | Alta | Vistas ejecutan correctamente; datos reales de BD |
| US-020 | Implementar `ReportesController`: GET `/reportes` y API endpoints JSON | 3 | Alta | Respuestas JSON correctas para consumo desde vistas |
| US-021 | Crear gráficos de ocupación semanal en CSS puro (sin librerías externas) | 3 | Media | Gráfico de barras responsive con animaciones de altura |
| US-022 | Implementar tabla imprimible para exportación básica | 2 | Baja | Estilos `@media print` ocultan elementos no necesarios |

### Sprint 6 — Pagos, WhatsApp y Reseñas (Semanas 11-12)

> **Objetivo:** Funcionalidades adicionales del MVP: pagos, recordatorios y calificaciones.

| ID | Historia de Usuario | Pts | Prioridad | Criterio SDD |
|---|---|:---:|:---:|---|
| US-023 | Implementar registro de pagos: tabla PAGOS, validación de monto, métodos Yape/Efectivo | 3 | Media | INV-10, INV-11, INV-12 validadas; pago vinculado a cita |
| US-024 | Simular recordatorios WhatsApp (`Console.WriteLine` en depuración) | 2 | Baja | Mensaje formateado visible en consola de VS 2022 al confirmar cita |
| US-025 | Implementar sistema de reseñas: calificación 1-5, comentario, solo citas completadas | 3 | Baja | INV-13, INV-14, INV-15 validadas; promedio de barbero actualizado |
| US-026 | Implementar enlace visible al Libro de Reclamaciones virtual (Ley N.° 29571) | 2 | Baja | Enlace visible en footer en todas las páginas públicas |

### Sprint 7 — Pruebas y Calidad (Semanas 13-14)

> **Objetivo:** Estabilización, cobertura de pruebas y documentación final.

| ID | Historia de Usuario | Pts | Prioridad | Criterio SDD |
|---|---|:---:|:---:|---|
| US-027 | Pruebas unitarias NUnit + Moq para `IReservaService` e `IAuthService` (cobertura > 70 %) | 8 | Alta | Todas las pruebas en verde en Test Explorer de VS 2022 |
| US-028 | Pruebas de integración EF Core + SQL Server LocalDB | 5 | Alta | Migraciones, seed y consultas LINQ verificadas |
| US-029 | Pruebas de usabilidad responsive en Chrome DevTools (iPhone SE, iPad, Desktop) | 3 | Media | Sin errores de layout en ninguno de los breakpoints |
| US-030 | Documentación final con capturas de pantalla reales del sistema funcionando | 3 | Alta | Informe completo; demo funcional en localhost:7001 para exposición |

---

## 7. Definition of Ready (DoR) y Definition of Done (DoD)

### 7.1 Definition of Ready (DoR)

Una historia de usuario está **LISTA** para entrar al sprint cuando cumple **TODOS** los siguientes criterios:

- [ ] Especificación SDD completa: escenarios Given-When-Then definidos y revisados
- [ ] Contrato de interfaz: firmas de métodos, DTOs y tipos de retorno documentados en C#
- [ ] Invariantes de negocio: reglas identificadas y numeradas (INV-XX)
- [ ] Criterios de aceptación: condiciones medibles y observables de finalización
- [ ] Estimación en story points: acordada (planning poker) entre los roles del equipo
- [ ] Sin dependencias bloqueantes: todas las historias previas necesarias están en Done
- [ ] Diseño de interfaz aprobado: wireframe o mockup validado para historias con UI

### 7.2 Definition of Done (DoD)

Una historia de usuario está **TERMINADA** cuando cumple **TODOS** los siguientes criterios:

- [ ] Código implementado y compilando sin warnings ni errores en Visual Studio 2022
- [ ] Pruebas unitarias pasan: NUnit + Moq, todas verdes en Test Explorer
- [ ] Pruebas de integración pasan: EF Core + SQL Server LocalDB
- [ ] Revisión de código: self-review con checklist de calidad completado
- [ ] Documentación técnica actualizada: comentarios XML en métodos públicos
- [ ] Demo funcional: historia desplegada y funcional en localhost:7001
- [ ] Especificación SDD actualizada: escenarios marcados como implementados

---

## 8. Riesgos Identificados y Plan de Mitigación

| ID | Riesgo | Probabilidad | Impacto | Estrategia | Plan de Mitigación |
|---|---|:---:|:---:|:---:|---|
| **R-01** | Docente rechaza el stack por no usar Visual Studio 2022 | Baja | Alto | Mitigar | Usar exclusivamente Visual Studio 2022 Community (logo morado). Documentar el stack en la portada del informe. |
| **R-02** | SQL Server LocalDB no funciona en PC del laboratorio | Media | Alto | Mitigar | Probar en múltiples PCs antes de la exposición. Documentar troubleshooting: `sqllocaldb start MSSQLLocalDB`, `Update-Database -Verbose`. |
| **R-03** | Concurrencia en reservas (doble reserva simultánea) | Media | Alto | Mitigar | Restricción UNIQUE en BD (barbero, fecha, hora). Validar con `AnyAsync` antes de `Add`. Capturar `DbUpdateException`. |
| **R-04** | Tiempo insuficiente para completar los 7 sprints | Media | Media | Mitigar | Priorizar historias de alta prioridad. Si es necesario, eliminar US-024 y US-026 del alcance del MVP. |
| **R-05** | Prototipo CSS no coincide con implementación Razor | Baja | Media | Mitigar | Mantener `style.css` y `app.js` como base. Adaptar selectores para Razor. Probar con Chrome DevTools tras cada cambio. |
| **R-06** | Pruebas unitarias con Moq fallan por configuración NuGet | Baja | Media | Mitigar | Instalar desde NuGet Package Manager: NUnit, NUnit3TestAdapter, Microsoft.NET.Test.Sdk, Moq. |

---

## 9. Matriz de Trazabilidad

| RF | Caso de Uso | Historia(s) | Entidad BD | Servicio | Controlador | Prueba |
|---|---|---|---|---|---|---|
| RF-01 | UC-02 | US-007 | Cliente | ReservaService | HomeController | ReservaServiceTests |
| RF-02 | UC-01, UC-02 | US-007, US-009, US-011 | Cita | ReservaService | HomeController | ReservaServiceTests |
| RF-03 | UC-01 | US-012 | Cita, HorarioBarbero | ReservaService | ApiController | ReservaServiceTests |
| RF-04 | UC-04 | US-024 | — | NotificacionService | WhatsAppController | Manual |
| RF-05 | UC-05, UC-06 | US-023 | Pago | PagoService | PagosController | PagoServiceTests |
| RF-06 | UC-09 | US-018 | Servicio | ServicioService | AdminController | ServicioServiceTests |
| RF-07 | UC-08 | US-016 | Cita | ReservaService | AdminController | ReservaServiceTests |
| RF-08 | UC-03, UC-08 | US-017 | Cita | ReservaService | AdminController | ReservaServiceTests |
| RF-09 | UC-10 | US-019, US-020, US-021 | Cita, Pago | ReporteService | ReportesController | ReporteServiceTests |
| RF-10 | UC-11 | US-025 | Resenia | ReseniaService | ReseniasController | ReseniaServiceTests |

---

## 10. Cronograma de Sprints

| Sprint | Período | Story Pts | Objetivo Principal |
|---|---|:---:|---|
| **Sprint 1** | Semanas 1 - 2 | 16 | Fundamentos y Persistencia: arquitectura de capas y BD |
| **Sprint 2** | Semanas 3 - 4 | 17 | Frontend Público: landing page y formulario de reserva |
| **Sprint 3** | Semanas 5 - 6 | 18 | Lógica de Reservas: backend, disponibilidad y concurrencia |
| **Sprint 4** | Semanas 7 - 8 | 19 | Panel Administrativo: login, dashboard y gestión de citas |
| **Sprint 5** | Semanas 9 - 10 | 11 | Reportes y Métricas: visualización de datos de negocio |
| **Sprint 6** | Semanas 11 - 12 | 10 | Pagos, WhatsApp y Reseñas: funcionalidades adicionales MVP |
| **Sprint 7** | Semanas 13 - 14 | 19 | Pruebas y Calidad: estabilización y documentación final |
| **Total** | **14 semanas** | **110** | **MVP completo listo para exposición** |

---

## 11. Glosario

| Término | Definición |
|---|---|
| **MVP** | Producto Mínimo Viable: versión del producto con funcionalidades suficientes para ser usable por clientes tempranos y generar retroalimentación real. |
| **SDD** | Specification Driven Development: metodología de desarrollo guiado por especificaciones formales en lenguaje natural (Given-When-Then) y contratos de código antes de la implementación. |
| **Scrum** | Marco ágil de trabajo iterativo e incremental con sprints, backlog y ceremonias definidas (planning, review, retrospectiva). |
| **Sprint** | Iteración de duración fija (2 semanas en este proyecto) al final de la cual se entrega un incremento funcional del producto. |
| **DoR** | Definition of Ready: conjunto de criterios que una historia de usuario debe cumplir antes de poder entrar a un sprint. |
| **DoD** | Definition of Done: conjunto de criterios que una historia de usuario debe cumplir para ser considerada terminada. |
| **Story Point** | Unidad de medida relativa para estimar el esfuerzo de implementación de una historia de usuario. |
| **ASP.NET Core MVC 8.0** | Framework de Microsoft para desarrollo web con patrón Modelo-Vista-Controlador, utilizado para la capa Web del sistema. |
| **EF Core** | Entity Framework Core: ORM de Microsoft para mapeo objeto-relacional que permite trabajar con la BD usando clases C# en lugar de SQL directo. |
| **LocalDB** | Motor SQL Server en modo usuario incluido en Visual Studio, ideal para desarrollo y pruebas locales. |
| **Anti-Forgery Token** | Token CSRF generado automáticamente por ASP.NET Core para proteger formularios contra ataques de falsificación de solicitudes. |
| **No-show** | Inasistencia del cliente a su cita reservada sin haber cancelado previamente, causando pérdida de tiempo e ingresos al barbero. |
| **INV-XX** | Código de Invariante de Negocio en la documentación SDD: regla que debe cumplirse siempre independientemente del estado del sistema. |

---

*CapponeSistema — Fase de Análisis v4.0 | Metodología Scrum + SDD*  
*IS-487 Gestión de Riesgos TI y Seguridad | UNSCH | Mayo 2026*

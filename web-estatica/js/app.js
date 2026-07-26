// ============================================================
// BarberStudio — App estática (sin backend). Datos en localStorage.
// ============================================================

const SERVICIOS = [
  { id: 1, nombre: "Corte Clásico", desc: "El corte tradicional que nunca pasa de moda.", precio: 25, dur: 30, emoji: "✂️" },
  { id: 2, nombre: "Corte Moderno", desc: "Fade, undercut y texturas actuales.", precio: 30, dur: 45, emoji: "💈" },
  { id: 3, nombre: "Arreglo de Barba", desc: "Perfilado y afeitado profesional.", precio: 20, dur: 20, emoji: "🧔" },
  { id: 4, nombre: "Combo Corte + Barba", desc: "La experiencia completa a precio especial.", precio: 45, dur: 60, emoji: "👑" },
];

const BARBEROS = [
  { id: 1, nombre: "Carlos López", especialidad: "Cortes clásicos", emoji: "💇‍♂️" },
  { id: 2, nombre: "Miguel Torres", especialidad: "Diseños modernos", emoji: "🧑‍🎤" },
];

const HORAS = ["09:00", "09:45", "10:30", "11:15", "12:00", "15:00", "15:45", "16:30", "17:15", "18:00", "18:45"];
const STORAGE_KEY = "barberstudio.reservas";

// --- Estado de la reserva en curso ---
const seleccion = { servicio: null, barbero: null, fecha: null, hora: null };
let pasoActual = 1;

// ============================================================
// Capa de datos: usa Supabase (nube) si está configurado;
// si no, cae a localStorage (solo este navegador).
// ============================================================
const cfg = window.APP_CONFIG || {};
const USANDO_NUBE = Boolean(cfg.SUPABASE_URL && cfg.SUPABASE_ANON_KEY);
let sb = null;
if (USANDO_NUBE && window.supabase) {
  sb = window.supabase.createClient(cfg.SUPABASE_URL, cfg.SUPABASE_ANON_KEY);
}

// Mapea la fila de la BD (snake_case) al objeto que usa la UI (camelCase)
function filaAReserva(row) {
  return {
    codigo: row.codigo,
    servicioId: row.servicio_id,
    servicioNombre: row.servicio_nombre,
    barberoId: row.barbero_id,
    barberoNombre: row.barbero_nombre,
    fecha: row.fecha,
    hora: row.hora,
    precio: Number(row.precio),
    nombre: row.nombre,
    telefono: row.telefono,
    email: row.email,
    creada: row.creada,
  };
}
function reservaAFila(r) {
  return {
    codigo: r.codigo,
    servicio_id: r.servicioId,
    servicio_nombre: r.servicioNombre,
    barbero_id: r.barberoId,
    barbero_nombre: r.barberoNombre,
    fecha: r.fecha,
    hora: r.hora,
    precio: r.precio,
    nombre: r.nombre,
    telefono: r.telefono,
    email: r.email || null,
  };
}

async function getReservas() {
  if (sb) {
    const { data, error } = await sb.from("reservas").select("*").order("fecha").order("hora");
    if (error) { console.error("Supabase select:", error); return []; }
    return (data || []).map(filaAReserva);
  }
  try { return JSON.parse(localStorage.getItem(STORAGE_KEY)) || []; }
  catch { return []; }
}

// Devuelve las horas ocupadas de un barbero en una fecha
async function getHorasOcupadas(barberoId, fecha) {
  if (sb) {
    const { data, error } = await sb
      .from("reservas").select("hora")
      .eq("barbero_id", barberoId).eq("fecha", fecha);
    if (error) { console.error("Supabase select horas:", error); return []; }
    return (data || []).map((r) => r.hora);
  }
  return getLocal()
    .filter((r) => r.barberoId === barberoId && r.fecha === fecha)
    .map((r) => r.hora);
}

async function guardarReserva(reserva) {
  if (sb) {
    const { error } = await sb.from("reservas").insert(reservaAFila(reserva));
    if (error) {
      // 23505 = violación de UNIQUE (horario ya tomado)
      if (error.code === "23505") return { ok: false, motivo: "ocupado" };
      console.error("Supabase insert:", error);
      return { ok: false, motivo: "error" };
    }
    return { ok: true };
  }
  const reservas = getLocal();
  reservas.push(reserva);
  localStorage.setItem(STORAGE_KEY, JSON.stringify(reservas));
  return { ok: true };
}

async function eliminarReserva(codigo) {
  if (sb) {
    const { error } = await sb.from("reservas").delete().eq("codigo", codigo);
    if (error) console.error("Supabase delete:", error);
  } else {
    const reservas = getLocal().filter((r) => r.codigo !== codigo);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(reservas));
  }
  await renderListaReservas();
}

function getLocal() {
  try { return JSON.parse(localStorage.getItem(STORAGE_KEY)) || []; }
  catch { return []; }
}
function generarCodigo() {
  const n = Math.floor(100000 + Math.random() * 900000);
  return "C" + n;
}

// --- Render de catálogo de servicios (sección superior) ---
function renderServiciosGrid() {
  const grid = document.getElementById("serviciosGrid");
  grid.innerHTML = SERVICIOS.map((s) => `
    <article class="servicio">
      <div class="servicio__emoji">${s.emoji}</div>
      <div class="servicio__nombre">${s.nombre}</div>
      <div class="servicio__desc">${s.desc}</div>
      <div class="servicio__precio">S/ ${s.precio.toFixed(2)}</div>
      <div class="servicio__dur">${s.dur} min</div>
    </article>`).join("");
}

// --- Render de opciones (paso 1 y 2) ---
function renderOpcionesServicio() {
  const cont = document.getElementById("opcionesServicio");
  cont.innerHTML = SERVICIOS.map((s) => `
    <div class="option" data-tipo="servicio" data-id="${s.id}">
      <span class="option__emoji">${s.emoji}</span>
      <div>
        <div class="option__title">${s.nombre}</div>
        <div class="option__sub">S/ ${s.precio.toFixed(2)} · ${s.dur} min</div>
      </div>
    </div>`).join("");
}
function renderOpcionesBarbero() {
  const cont = document.getElementById("opcionesBarbero");
  cont.innerHTML = BARBEROS.map((b) => `
    <div class="option" data-tipo="barbero" data-id="${b.id}">
      <span class="option__emoji">${b.emoji}</span>
      <div>
        <div class="option__title">${b.nombre}</div>
        <div class="option__sub">${b.especialidad}</div>
      </div>
    </div>`).join("");
}

// --- Render de horas disponibles (paso 3) ---
async function renderHoras() {
  const cont = document.getElementById("opcionesHora");
  cont.innerHTML = `<div class="empty">Cargando horarios…</div>`;
  const ocupadas = await getHorasOcupadas(seleccion.barbero?.id, seleccion.fecha);

  cont.innerHTML = HORAS.map((h) => {
    const taken = ocupadas.includes(h);
    const sel = seleccion.hora === h ? "is-selected" : "";
    return `<div class="hora ${taken ? "is-taken" : ""} ${sel}" data-hora="${h}">${h}</div>`;
  }).join("");
}

// --- Selección de opciones ---
document.addEventListener("click", (e) => {
  const opt = e.target.closest(".option");
  if (opt) {
    const tipo = opt.dataset.tipo;
    const id = Number(opt.dataset.id);
    opt.parentElement.querySelectorAll(".option").forEach((o) => o.classList.remove("is-selected"));
    opt.classList.add("is-selected");
    if (tipo === "servicio") seleccion.servicio = SERVICIOS.find((s) => s.id === id);
    if (tipo === "barbero") seleccion.barbero = BARBEROS.find((b) => b.id === id);
  }

  const hora = e.target.closest(".hora");
  if (hora && !hora.classList.contains("is-taken")) {
    hora.parentElement.querySelectorAll(".hora").forEach((h) => h.classList.remove("is-selected"));
    hora.classList.add("is-selected");
    seleccion.hora = hora.dataset.hora;
  }
});

// --- Navegación de pasos ---
function irAPaso(paso) {
  pasoActual = paso;
  document.querySelectorAll(".panel").forEach((p) => p.classList.toggle("is-active", Number(p.dataset.panel) === paso));
  document.querySelectorAll(".step").forEach((s) => {
    const n = Number(s.dataset.step);
    s.classList.toggle("is-active", n === paso);
    s.classList.toggle("is-done", n < paso);
  });
  if (paso === 3) renderHoras();
  if (paso === 4) renderResumen();
  // renderHoras es async; su resultado se pinta al resolverse.
  document.getElementById("reservar").scrollIntoView({ behavior: "smooth" });
}

function validarPaso(paso) {
  if (paso === 1 && !seleccion.servicio) { alert("Elige un servicio para continuar."); return false; }
  if (paso === 2 && !seleccion.barbero) { alert("Elige un barbero para continuar."); return false; }
  if (paso === 3) {
    seleccion.fecha = document.getElementById("fecha").value;
    if (!seleccion.fecha) { alert("Elige una fecha."); return false; }
    if (!seleccion.hora) { alert("Elige una hora disponible."); return false; }
  }
  return true;
}

document.querySelectorAll("[data-next]").forEach((btn) =>
  btn.addEventListener("click", () => { if (validarPaso(pasoActual)) irAPaso(pasoActual + 1); })
);
document.querySelectorAll("[data-prev]").forEach((btn) =>
  btn.addEventListener("click", () => irAPaso(pasoActual - 1))
);

// --- Resumen (paso 4) ---
function renderResumen() {
  const { servicio, barbero, fecha, hora } = seleccion;
  document.getElementById("resumen").innerHTML = `
    <div><strong>Servicio:</strong> ${servicio.emoji} ${servicio.nombre} — S/ ${servicio.precio.toFixed(2)}</div>
    <div><strong>Barbero:</strong> ${barbero.nombre}</div>
    <div><strong>Fecha:</strong> ${fecha} · <strong>Hora:</strong> ${hora}</div>`;
}

// --- Fecha mínima = hoy ---
function initFecha() {
  const input = document.getElementById("fecha");
  const hoy = new Date().toISOString().split("T")[0];
  input.min = hoy;
  input.value = hoy;
}

// --- Enviar reserva ---
document.getElementById("reservaForm").addEventListener("submit", async (e) => {
  e.preventDefault();
  const nombre = document.getElementById("nombre").value.trim();
  const telefono = document.getElementById("telefono").value.trim();
  const email = document.getElementById("email").value.trim();

  if (!nombre) { alert("Ingresa tu nombre."); return; }
  if (!/^\d{9}$/.test(telefono)) { alert("El teléfono debe tener exactamente 9 dígitos."); return; }

  const btn = e.submitter;
  if (btn) { btn.disabled = true; btn.textContent = "Guardando…"; }

  const reserva = {
    codigo: generarCodigo(),
    servicioId: seleccion.servicio.id,
    servicioNombre: seleccion.servicio.nombre,
    barberoId: seleccion.barbero.id,
    barberoNombre: seleccion.barbero.nombre,
    fecha: seleccion.fecha,
    hora: seleccion.hora,
    precio: seleccion.servicio.precio,
    nombre, telefono, email,
    creada: new Date().toISOString(),
  };

  const res = await guardarReserva(reserva);
  if (btn) { btn.disabled = false; btn.textContent = "Confirmar reserva"; }

  if (!res.ok) {
    if (res.motivo === "ocupado") { alert("Ese horario acaba de ocuparse. Elige otra hora."); irAPaso(3); }
    else { alert("No se pudo guardar la reserva. Intenta de nuevo."); }
    return;
  }
  mostrarConfirmacion(reserva);
  resetFormulario();
});

// --- Modal de confirmación ---
function mostrarConfirmacion(reserva) {
  document.getElementById("codigoReserva").textContent = reserva.codigo;
  document.getElementById("modalDetalle").innerHTML =
    `${reserva.servicioNombre} con ${reserva.barberoNombre}<br>${reserva.fecha} a las ${reserva.hora} · S/ ${reserva.precio.toFixed(2)}`;
  document.getElementById("modalConfirmacion").classList.add("is-open");
}
document.getElementById("cerrarModal").addEventListener("click", () =>
  document.getElementById("modalConfirmacion").classList.remove("is-open")
);

function resetFormulario() {
  seleccion.servicio = null; seleccion.barbero = null; seleccion.hora = null;
  document.getElementById("reservaForm").reset();
  document.querySelectorAll(".option, .hora").forEach((el) => el.classList.remove("is-selected"));
  initFecha();
  irAPaso(1);
}

// --- Modal "Mis reservas" ---
async function renderListaReservas() {
  const cont = document.getElementById("listaReservas");
  cont.innerHTML = `<div class="empty">Cargando…</div>`;
  const reservas = (await getReservas()).sort((a, b) => (a.fecha + a.hora).localeCompare(b.fecha + b.hora));
  if (!reservas.length) { cont.innerHTML = `<div class="empty">Aún no hay reservas.</div>`; return; }
  cont.innerHTML = reservas.map((r) => `
    <div class="reserva-item">
      <div>
        <div class="reserva-item__cod">${r.codigo}</div>
        <div>${r.servicioNombre} · ${r.barberoNombre}</div>
        <div class="reserva-item__meta">${r.fecha} a las ${r.hora} · ${r.nombre} · S/ ${r.precio.toFixed(2)}</div>
      </div>
      <button class="btn btn--ghost" data-cancelar="${r.codigo}">Cancelar</button>
    </div>`).join("");
}
document.getElementById("navMisReservas").addEventListener("click", (e) => {
  e.preventDefault();
  renderListaReservas();
  document.getElementById("modalReservas").classList.add("is-open");
});
document.getElementById("cerrarReservas").addEventListener("click", () =>
  document.getElementById("modalReservas").classList.remove("is-open")
);
document.getElementById("listaReservas").addEventListener("click", (e) => {
  const cod = e.target.dataset.cancelar;
  if (cod && confirm("¿Cancelar esta reserva?")) eliminarReserva(cod);
});

// Cerrar modales al hacer clic fuera
document.querySelectorAll(".modal").forEach((m) =>
  m.addEventListener("click", (e) => { if (e.target === m) m.classList.remove("is-open"); })
);

// --- Init ---
renderServiciosGrid();
renderOpcionesServicio();
renderOpcionesBarbero();
initFecha();

// Indicador de modo de almacenamiento
const modo = document.getElementById("modoDatos");
if (modo) {
  modo.textContent = USANDO_NUBE
    ? "Reservas guardadas en la nube (Supabase)."
    : "Los datos se guardan solo en tu navegador (configura Supabase para la nube).";
}

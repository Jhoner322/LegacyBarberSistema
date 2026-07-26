-- ============================================================
-- BarberStudio — Configuración de la base de datos en Supabase
-- ------------------------------------------------------------
-- Cómo usarlo:
-- 1. En tu proyecto de Supabase abre "SQL Editor".
-- 2. Pega TODO este archivo y pulsa "Run".
-- Esto crea la tabla "reservas" y las reglas de seguridad (RLS)
-- para que la app estática pueda crear, ver y cancelar reservas.
-- ============================================================

create table if not exists public.reservas (
    id              bigint generated always as identity primary key,
    codigo          text not null unique,
    servicio_id     int  not null,
    servicio_nombre text not null,
    barbero_id      int  not null,
    barbero_nombre  text not null,
    fecha           date not null,
    hora            text not null,
    precio          numeric(10,2) not null,
    nombre          text not null,
    telefono        text not null,
    email           text,
    creada          timestamptz not null default now(),

    -- Un barbero no puede tener dos reservas a la misma fecha y hora
    constraint uq_barbero_fecha_hora unique (barbero_id, fecha, hora)
);

-- Índice para consultar horarios ocupados rápido
create index if not exists ix_reservas_barbero_fecha
    on public.reservas (barbero_id, fecha);

-- ============================================================
-- Row Level Security (RLS)
-- Demo pública: cualquiera puede crear, leer y borrar reservas
-- con la "anon key". Para un sistema real deberías restringir esto.
-- ============================================================
alter table public.reservas enable row level security;

drop policy if exists "reservas_select_publico" on public.reservas;
create policy "reservas_select_publico"
    on public.reservas for select
    using (true);

drop policy if exists "reservas_insert_publico" on public.reservas;
create policy "reservas_insert_publico"
    on public.reservas for insert
    with check (true);

drop policy if exists "reservas_delete_publico" on public.reservas;
create policy "reservas_delete_publico"
    on public.reservas for delete
    using (true);

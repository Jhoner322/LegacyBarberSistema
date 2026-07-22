// ============================================================
// Configuración de Supabase (base de datos en la nube)
// ------------------------------------------------------------
// 1. Crea un proyecto gratis en https://supabase.com
// 2. Ve a Project Settings -> API y copia:
//      - Project URL         -> SUPABASE_URL
//      - Project API keys -> "anon public" -> SUPABASE_ANON_KEY
// 3. Pega esos dos valores aquí abajo.
//
// La "anon public key" es SEGURA de exponer en el frontend: el acceso
// real lo controlan las políticas RLS del archivo supabase-setup.sql.
//
// Si dejas estos valores vacíos, la app sigue funcionando pero guarda
// las reservas SOLO en el navegador (localStorage), sin nube.
// ============================================================

window.APP_CONFIG = {
  SUPABASE_URL: "",
  SUPABASE_ANON_KEY: "",
};

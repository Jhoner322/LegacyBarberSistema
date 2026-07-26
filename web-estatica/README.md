# BarberStudio — App estática (GitHub Pages)

Versión **estática** (HTML/CSS/JS puro) de un sistema de reservas de barbería,
parecida a LegacyBarber pero con otra interfaz. Se despliega **gratis en GitHub Pages**.

**Almacenamiento de las reservas (2 modos):**
- **Nube (recomendado):** si configuras **Supabase** (Postgres gratis en la nube),
  las reservas se guardan de verdad en la nube y se comparten entre todos los visitantes.
- **Local (por defecto):** si no configuras Supabase, las reservas se guardan solo en el
  `localStorage` del navegador (cada visitante ve las suyas).

## Base de datos en la nube (Supabase)

1. Crea una cuenta y un proyecto gratis en https://supabase.com
2. En el **SQL Editor** de tu proyecto, pega y ejecuta el archivo
   [`supabase-setup.sql`](supabase-setup.sql) (crea la tabla `reservas` + reglas de seguridad).
3. Ve a **Project Settings → API** y copia:
   - **Project URL**
   - **Project API keys → `anon public`**
4. Pega esos dos valores en [`js/config.js`](js/config.js):
   ```js
   window.APP_CONFIG = {
     SUPABASE_URL: "https://TU-PROYECTO.supabase.co",
     SUPABASE_ANON_KEY: "eyJhbGciOi...",
   };
   ```
   > La `anon public key` es segura de poner en el frontend: el acceso lo controlan
   > las políticas RLS del SQL. **Nunca** pongas la `service_role` key aquí.
5. Haz commit y push. Listo: las reservas ya se guardan en la nube.

## Cómo publicarla (una sola vez)

1. Haz merge de este PR a `main`.
2. En GitHub ve a **Settings → Pages** y en **"Build and deployment" → Source**
   selecciona **"GitHub Actions"**.
3. El workflow `.github/workflows/pages.yml` se ejecuta solo (o lánzalo desde la
   pestaña **Actions**). Al terminar, tu sitio queda en:

   ```
   https://Jhoner322.github.io/LegacyBarberSistema/
   ```

Cada vez que cambies algo dentro de `web-estatica/` y hagas push a `main`,
se vuelve a desplegar automáticamente.

## Probar en local

Abre `web-estatica/index.html` en el navegador, o levanta un servidor simple:

```bash
cd web-estatica
python3 -m http.server 8080
# abre http://localhost:8080
```

## Estructura

```
web-estatica/
├── index.html      # Página única: landing + servicios + flujo de reserva
├── css/style.css   # Tema claro (teal + dorado), responsive
└── js/app.js       # Lógica: pasos, validaciones y persistencia en localStorage
```

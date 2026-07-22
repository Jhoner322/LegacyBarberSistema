# BarberStudio — App estática (GitHub Pages)

Versión **estática** (HTML/CSS/JS puro) de un sistema de reservas de barbería,
parecida a LegacyBarber pero con otra interfaz. **No tiene backend ni base de datos**:
las reservas se guardan en el `localStorage` del navegador.

Se despliega **gratis en GitHub Pages** con GitHub Actions.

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

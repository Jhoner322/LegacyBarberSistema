# Guia de despliegue en SmarterASP.NET (con GitHub Actions)

Esta guia explica como poner **LegacyBarber** en internet usando **SmarterASP.NET**
(hosting Windows con ASP.NET Core + SQL Server) y despliegue automatico desde GitHub.

Cada vez que hagas `push` a la rama `main`, GitHub compila el proyecto y lo sube
solo al servidor por FTP. No tienes que publicar a mano.

---

## Resumen del flujo

```
git push a main  ->  GitHub Actions  ->  dotnet publish  ->  subir por FTP  ->  SmarterASP
                                                                                    |
                                          la app crea las tablas y datos (EnsureCreated)
                                                                                    |
                                                                            Azure/SQL en la nube
```

La cadena de conexion **NO** se guarda en el repositorio: se guarda como *secreto*
en GitHub y se inyecta durante el despliegue en `appsettings.Production.json`.

---

## Paso 1 — Crear la cuenta y la base de datos en SmarterASP.NET

1. Registrate en https://www.smarterasp.net (tienen prueba gratis, sin tarjeta).
2. En el panel de control abre **MSSQL Manager** y crea una base de datos.
3. Anota estos datos que te da el panel:
   - **Servidor / Data Source** (ej. `SQL5109.site4now.net`)
   - **Nombre de la base de datos** (ej. `db_xxxxxx`)
   - **Usuario** y **Contrasena**
4. Con esos datos arma tu cadena de conexion (ver ejemplo en
   `LegacyBarber.Web/appsettings.Production.json.example`):

   ```
   Data Source=SQL5109.site4now.net;Initial Catalog=db_xxxxxx;User Id=db_xxxxxx_admin;Password=TU_PASSWORD;TrustServerCertificate=True;Encrypt=False
   ```

> No necesitas ejecutar el script SQL a mano: al arrancar, la app crea las tablas
> y los datos iniciales automaticamente (`context.Database.EnsureCreated()` en `Program.cs`).

## Paso 2 — Obtener los datos FTP de SmarterASP

En el panel de control, seccion **Websites -> FTP Accounts** (o similar), anota:
- **Host / Servidor FTP** (ej. `ftp.site4now.net` o una IP)
- **Usuario FTP**
- **Contrasena FTP**

La carpeta raiz del sitio en SmarterASP suele ser `/wwwroot/`
(ya esta configurada asi en el workflow; cambiala si tu hosting usa otra).

## Paso 3 — Configurar los secretos en GitHub

En tu repositorio de GitHub ve a:
**Settings -> Secrets and variables -> Actions -> New repository secret**

Crea estos 4 secretos:

| Nombre del secreto      | Valor                                                        |
|-------------------------|-------------------------------------------------------------|
| `FTP_SERVER`            | Host FTP de SmarterASP (ej. `ftp.site4now.net`)             |
| `FTP_USERNAME`          | Usuario FTP                                                  |
| `FTP_PASSWORD`          | Contrasena FTP                                               |
| `DB_CONNECTION_STRING`  | La cadena de conexion completa del Paso 1                    |

## Paso 4 — Desplegar

Haz un push a `main` (o lanza el workflow a mano desde la pestana **Actions**):

```bash
git push origin main
```

Sigue el progreso en la pestana **Actions** de GitHub. Cuando termine en verde,
tu sitio estara disponible en la URL que te dio SmarterASP.

---

## Notas

- El archivo real `appsettings.Production.json` esta ignorado por git (`.gitignore`)
  para que la contrasena nunca se suba al repositorio.
- Si cambias de hosting o de carpeta raiz, edita `server-dir` en
  `.github/workflows/deploy.yml`.
- Para probar en local sigue usando `appsettings.json` /
  `appsettings.Development.json` con tu SQL Server local.

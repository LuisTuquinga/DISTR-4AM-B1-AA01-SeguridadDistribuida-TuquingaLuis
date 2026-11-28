# DISTR-4AM-B1-AA01-SeguridadDistribuida-TuquingaLuis

Sistema distribuido de **autenticación, gestión de perfiles de usuario y notificaciones por correo** construido con **.NET 9** y **SQL Server**, aplicando seguridad basada en **ASP.NET Core Identity**, **JWT (JSON Web Tokens)**, **Google OAuth 2.0 / OpenID Connect** y **API Key** para comunicación interna entre microservicios.

---

## Arquitectura del Sistema

El proyecto sigue una arquitectura de microservicios con base de datos independiente por servicio (*Database per Service*):

| Microservicio | Puerto | Base de Datos | Responsabilidad |
| :--- | :---: | :--- | :--- |
| **Auth.Api** | `5100` | `AuthDB` | Registro, login, emisión de JWT, roles, administración de cuentas, recuperación de contraseña y Google OAuth. |
| **Usuarios.Api** | `5200` | `UsuariosDB` | Gestión de perfiles de usuario (consulta, edición propia y listado para administradores). |
| **Notificaciones.Api** | `5300` | `NotificacionesDB` | Envío de correos electrónicos vía SMTP (Gmail) y registro del historial de notificaciones. |

### Diagrama ASCII

```text
                       [ Cliente / Postman / Swagger ]
                                      |
         +----------------------------+----------------------------+
         |                            |                            |
         v (5100)                     v (5200)                     v (5300)
+-----------------+          +-----------------+          +---------------------+
|    Auth.Api     | -------> |  Usuarios.Api   |          | Notificaciones.Api  |
|  Identity + JWT | X-Api-Key|  Perfiles (JWT) |          |   SMTP + Historial  |
+--------+--------+          +--------+--------+          +----------+----------+
         |                            |                              ^
         |                            |        X-Api-Key             |
         +----------------------------+------------------------------+
         |                            |                              |
         v                            v                              v
   [ AuthDB ]                  [ UsuariosDB ]               [ NotificacionesDB ]
```

Para más detalle sobre el flujo de seguridad, ver [diagrama_arquitectura.md](diagrama_arquitectura.md).

---

## Endpoints Principales

### Auth.Api (`http://localhost:5100`)

| Método | Ruta | Auth | Descripción |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/registro` | Pública | Registra usuario, crea perfil en `Usuarios.Api` y envía correo de bienvenida. |
| `POST` | `/api/auth/login` | Pública | Valida credenciales y devuelve el token JWT. |
| `POST` | `/api/auth/cambiar-password` | JWT | Cambia la contraseña del usuario autenticado. |
| `POST` | `/api/auth/recuperar-password` | Pública | Genera token de recuperación y lo envía por correo vía `Notificaciones.Api`. |
| `POST` | `/api/auth/restablecer-password` | Pública | Restablece la contraseña usando el token recibido. |
| `POST` | `/api/auth/google` | Pública | Valida un `IdToken` de Google y emite un JWT propio del sistema. |
| `GET` | `/api/auth/google-login` | Pública | Inicia el flujo OAuth web con Google. |
| `GET` | `/api/auth/google-callback` | Pública | Callback de Google OAuth que devuelve el JWT generado. |
| `GET` | `/api/admin/usuarios` | Admin (JWT) | Lista todos los usuarios registrados. |
| `PUT` | `/api/admin/asignar-rol` | Admin (JWT) | Asigna un rol (`Usuario` o `Administrador`) a un usuario. |
| `PUT` | `/api/admin/cambiar-estado` | Admin (JWT) | Habilita o deshabilita una cuenta (`Activo: true/false`). |

### Usuarios.Api (`http://localhost:5200`)

| Método | Ruta | Auth | Descripción |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/perfiles/interno` | `X-Api-Key` | Endpoint interno llamado por `Auth.Api` al registrar un usuario. |
| `GET` | `/api/perfiles/mio` | JWT | Devuelve el perfil del usuario autenticado. |
| `PUT` | `/api/perfiles/mio` | JWT | Actualiza teléfono, ciudad y dirección del usuario autenticado. |
| `GET` | `/api/perfiles/{usuarioId}` | JWT | Obtiene un perfil por ID (solo el dueño o un `Administrador`; si es ajeno devuelve `403`). |
| `GET` | `/api/perfiles` | Admin (JWT) | Lista todos los perfiles de usuario. |

### Notificaciones.Api (`http://localhost:5300`)

| Método | Ruta | Auth | Descripción |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/notificaciones/enviar` | `X-Api-Key` | Endpoint interno para enviar correos vía SMTP y guardar registro. |
| `GET` | `/api/notificaciones/historial` | Pública / Consulta | Lista el historial de correos enviados y errores registrados. |

---

## Requisitos Previos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (LocalDB o SQL Server Express / Developer)
- Herramienta EF Core CLI (`dotnet tool install --global dotnet-ef`)
- Postman (para importar la colección de pruebas)

---

## Instalación y Puesta en Marcha

### 1. Crear las bases de datos

Ejecutar el script [BaseDatos_AA01.sql](BaseDatos_AA01.sql) en SQL Server Management Studio (SSMS) o Azure Data Studio para crear `AuthDB`, `UsuariosDB` y `NotificacionesDB`.

*(Nota: También puedes dejar que EF Core cree las bases al aplicar las migraciones si la cadena de conexión apunta a tu instancia).*

### 2. Configurar User Secrets

Los secretos sensibles no están en el repositorio. Configúralos siguiendo [CONFIGURACION_SECRETS.md](CONFIGURACION_SECRETS.md) o ejecutando `dotnet user-secrets` en cada proyecto (`Jwt:Secret`, `ServicioInterno:ApiKey`, `Admin:Email`, `Admin:Password`, `Smtp:Usuario`, `Smtp:Password`, `Google:ClientId` y `Google:ClientSecret`).

### 3. Aplicar Migraciones de Entity Framework Core

Ejecutar en cada microservicio:

```powershell
# Auth.Api
cd Auth.Api
dotnet ef migrations add InitialCreate
dotnet ef database update

# Usuarios.Api
cd ..\Usuarios.Api
dotnet ef migrations add InitialCreate
dotnet ef database update

# Notificaciones.Api
cd ..\Notificaciones.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Levantar los 3 microservicios

Abrir **3 terminales** (una por microservicio) y ejecutar:

```powershell
# Terminal 1 - Auth.Api (puerto 5100)
cd Auth.Api
dotnet run --urls "http://localhost:5100"

# Terminal 2 - Usuarios.Api (puerto 5200)
cd Usuarios.Api
dotnet run --urls "http://localhost:5200"

# Terminal 3 - Notificaciones.Api (puerto 5300)
cd Notificaciones.Api
dotnet run --urls "http://localhost:5300"
```

Swagger queda disponible en:
- `http://localhost:5100/swagger`
- `http://localhost:5200/swagger`
- `http://localhost:5300/swagger`

Al iniciar `Auth.Api` por primera vez, el seeder crea automáticamente los roles `Administrador` y `Usuario`, junto con la cuenta administradora configurada en User Secrets (`Admin:Email` / `Admin:Password`).

---

## Pruebas en Postman

Importar los dos archivos ubicados en la carpeta `postman/`:
1. [AA01_SeguridadDistribuida.postman_collection.json](postman/AA01_SeguridadDistribuida.postman_collection.json)
2. [AA01_Environment.postman_environment.json](postman/AA01_Environment.postman_environment.json)

La colección incluye **16 casos de prueba** organizados por carpetas:
- **Auth.Api:** registro, login (guarda automáticamente `{{token}}`), registro duplicado, cambiar contraseña, recuperar contraseña, restablecer contraseña y Google Auth.
- **Usuarios.Api:** ver perfil propio, editar perfil, ver perfil sin token (`401`), ver perfil ajeno (`403`) y listar perfiles como admin.
- **Admin:** login admin (guarda `{{tokenAdmin}}`), listar usuarios, asignar rol y habilitar/deshabilitar cuenta.
- **Notificaciones.Api:** consultar historial de envíos.
- **Pruebas de error:** comportamiento cuando `Usuarios.Api` o `Notificaciones.Api` están caídos durante el registro o recuperación.

---

## Notas sobre Google OAuth 2.0

1. En Google Cloud Console debes crear un **ID de cliente de OAuth** de tipo **Aplicación web**.
2. Registra como URI de redireccionamiento autorizado:
   - `http://localhost:5100/api/auth/google-callback`
   - `http://localhost:5100/signin-google`
3. Configura `Google:ClientId` y `Google:ClientSecret` en los User Secrets de `Auth.Api`.
4. Para probar desde el navegador, entra a `http://localhost:5100/api/auth/google-login`. Para probar desde Postman (`POST /api/auth/google`), envía un `IdToken` válido obtenido desde Google OAuth Playground o un frontend con Google Sign-In.

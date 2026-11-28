# Diagrama de Arquitectura Distribuida - AA01

El sistema está compuesto por **tres microservicios independientes** desarrollados en ASP.NET Core 9, cada uno con su propia base de datos en SQL Server (patrón *Database per Service*), comunicándose de forma síncrona mediante HTTP/REST.

## Diagrama ASCII

```text
+-----------------------------------------------------------------------+
|                       CLIENTE (Postman / Web / Swagger)               |
+-----------------------------------+-----------------------------------+
                                    |
         +--------------------------+--------------------------+
         | HTTP + JWT Bearer        | HTTP + JWT Bearer        | HTTP
         v                          v                          v
+------------------+      +------------------+      +-------------------+
|    Auth.Api      |      |   Usuarios.Api   |      | Notificaciones.Api|
|   Puerto: 5100   |      |   Puerto: 5200   |      |   Puerto: 5300    |
|                  |      |                  |      |                   |
| - ASP.NET        |      | - Perfiles       |      | - Envío SMTP      |
|   Identity       |      | - Validación JWT |      | - Historial       |
| - Emisión JWT    |      | - Auth por Rol   |      | - Auth X-Api-Key  |
| - Google OAuth   |      | - Endpoint       |      |   (para /enviar)  |
| - Roles / Admin  |      |   interno        |      |                   |
+--------+---------+      +--------+---------+      +---------+---------+
         |                         ^                          ^
         |  POST /api/perfiles/    |                          |
         |  interno                |                          |
         |  (Header: X-Api-Key)    |                          |
         +-------------------------+                          |
         |                                                    |
         |  POST /api/notificaciones/enviar                   |
         |  (Header: X-Api-Key)                               |
         +----------------------------------------------------+
         |                         |                          |
         v                         v                          v
+------------------+      +------------------+      +-------------------+
|   SQL Server     |      |   SQL Server     |      |    SQL Server     |
|    [AuthDB]      |      |   [UsuariosDB]   |      | [NotificacionesDB]|
|                  |      |                  |      |                   |
| - AspNetUsers    |      | - Perfiles       |      | - Registro        |
| - AspNetRoles    |      |                  |      |   Notificaciones  |
| - Identidades    |      |                  |      |                   |
|   Externas       |      |                  |      |                   |
+------------------+      +------------------+      +-------------------+
         |                                                    |
         v (OAuth 2.0 / OIDC)                                 v (SMTP TLS)
+------------------+                                +-------------------+
|   Google OAuth   |                                |   Servidor Gmail  |
|   Accounts API   |                                |  smtp.gmail.com   |
+------------------+                                +-------------------+
```

## Flujo de seguridad y comunicación

1. **Autenticación externa (Cliente -> Microservicios):**
   - El usuario se registra o inicia sesión en `Auth.Api` (`http://localhost:5100`).
   - `Auth.Api` valida las credenciales contra `AuthDB` (ASP.NET Core Identity) o valida el token con Google OAuth.
   - Si es válido, `Auth.Api` genera un **JWT** firmado con HS256 usando `Jwt:Secret` que incluye los claims `sub` (UserId), `email`, `name` y `role`.
   - El cliente envía ese JWT en la cabecera `Authorization: Bearer <token>` hacia `Usuarios.Api` (`http://localhost:5200`).
   - `Usuarios.Api` valida el JWT de forma stateless usando el mismo `Jwt:Secret`, sin necesidad de consultar a `Auth.Api` en cada petición.

2. **Comunicación interna (Auth.Api -> Usuarios.Api / Notificaciones.Api):**
   - Cuando se registra un usuario nuevo, `Auth.Api` llama a `Usuarios.Api` (`POST /api/perfiles/interno`) para crear su perfil en `UsuariosDB`, y a `Notificaciones.Api` (`POST /api/notificaciones/enviar`) para enviar el correo de bienvenida.
   - Cuando se solicita recuperar contraseña, `Auth.Api` genera el token de recuperación y llama a `Notificaciones.Api` para enviarlo por correo.
   - Estas llamadas internas no usan JWT de usuario, sino una clave compartida en la cabecera `X-Api-Key` (`ServicioInterno:ApiKey`).

3. **Tolerancia a fallos básica:**
   - Si `Usuarios.Api` o `Notificaciones.Api` están caídos durante un registro, `Auth.Api` captura la excepción de red y responde con el código de error correspondiente o registra el fallo sin colapsar el servicio principal.

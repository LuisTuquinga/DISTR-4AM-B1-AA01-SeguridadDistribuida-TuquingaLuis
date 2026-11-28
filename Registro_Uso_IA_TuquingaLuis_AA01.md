# Registro de Uso de IA y Fuentes Consultadas - AA01

**Estudiante:** Luis Tuquinga  
**Asignatura:** Diseño de Arquitecturas Distribuidas (4AM-B1)  
**Proyecto:** DISTR-4AM-B1-AA01-SeguridadDistribuida-TuquingaLuis  

---

## 1. Registro de Consultas a Herramientas de IA

Durante el desarrollo de la práctica se utilizó asistencia de IA únicamente para resolver dudas puntuales de configuración y sintaxis en .NET 9. Todo el código obtenido fue revisado, probado localmente y adaptado a la estructura de los tres microservicios del proyecto.

| Herramienta | Solicitud (Prompt resumido) | Propósito | Aporte Propio | Errores Corregidos |
| :--- | :--- | :--- | :--- | :--- |
| ChatGPT / Claude | *"¿Cómo configurar ASP.NET Core Identity con Entity Framework Core y SQL Server en .NET 9 agregando campos personalizados a IdentityUser?"* | Entender cómo extender `IdentityUser` con propiedades propias (`Nombres`, `Apellidos`, `Activo`) y registrarlo en `AuthDbContext`. | Se diseñó la entidad `ApplicationUser` y la tabla `IdentidadesExternas` con índice único compuesto `(Proveedor, ProveedorId)`, además del seeder de roles y usuario administrador. | La IA sugería usar `AddDefaultIdentity` (pensado para Razor Pages), lo cual causaba conflictos con Web API; se cambió a `AddIdentity<ApplicationUser, IdentityRole>` con `AddEntityFrameworkStores<AuthDbContext>()`. |
| ChatGPT / Claude | *"¿Cómo generar y validar un token JWT con claims de rol en ASP.NET Core usando JwtSecurityTokenHandler?"* | Configurar la emisión del JWT en `Auth.Api` y la validación stateless en `Usuarios.Api`. | Se implementó `JwtService` en `Auth.Api` leyendo la clave desde `dotnet user-secrets` (`Jwt:Secret`) y se configuró `AddJwtBearer` en ambos servicios con `ClockSkew = TimeSpan.Zero`. | En la validación de `Usuarios.Api`, la IA omitió mapear `RoleClaimType = ClaimTypes.Role` explícitamente y usaba una clave fija en `appsettings.json`; se movió la clave a User Secrets. |
| ChatGPT / Claude | *"¿Qué diferencia hay entre OAuth 2.0 y OpenID Connect y cómo validar un id_token de Google en C#?"* | Aclarar el flujo de autenticación con Google para el endpoint `/api/auth/google` y `/api/auth/google-login`. | Se integró `GoogleJsonWebSignature.ValidateAsync` junto con `AddGoogle` para soportar tanto el flujo web de callback como el envío directo de `id_token` desde Postman/cliente. | Al inicio se intentó validar el `access_token` en lugar del `id_token`, lo que fallaba con `InvalidJwtException`; se ajustó el DTO `GoogleAuthDto` para recibir `IdToken`. |
| ChatGPT / Claude | *"¿Cómo enviar correos con SmtpClient de System.Net.Mail usando Gmail y TLS en .NET?"* | Implementar el servicio de envío de correos en `Notificaciones.Api` para bienvenida y recuperación de contraseña. | Se creó `EmailService` con plantillas HTML en español, registro en `NotificacionesDB` (estado `Enviado` o `Error`) y manejo de excepciones para que no bloquee el flujo si falla el SMTP. | La IA recomendaba puerto 465 con `EnableSsl = true`, pero `SmtpClient` de .NET requiere puerto 587 (STARTTLS) para Gmail; se corrigió el puerto a `587` y se usó App Password en User Secrets. |
| ChatGPT / Claude | *"¿Cómo proteger un endpoint interno entre microservicios en ASP.NET Core usando una cabecera X-Api-Key?"* | Evitar que endpoints internos (`/api/perfiles/interno` y `/api/notificaciones/enviar`) queden expuestos públicamente sin autorización. | Se implementó la validación del header `X-Api-Key` comparando contra `ServicioInterno:ApiKey` almacenado en User Secrets y se configuró `HttpClient` en `Auth.Api` para enviarlo automáticamente. | Se tuvo que verificar que en Swagger/Postman el header se envíe exactamente como `X-Api-Key` y retornar `401 Unauthorized` cuando falta o no coincide. |

---

## 2. Verificación y Adaptación

- Se verificó la compilación de los tres proyectos (`Auth.Api`, `Usuarios.Api`, `Notificaciones.Api`) mediante `dotnet build` y la solución completa.
- Se movieron todas las credenciales sensibles (`Jwt:Secret`, `ServicioInterno:ApiKey`, `Admin:Password`, `Smtp:Password`, `Google:ClientSecret`) fuera de `appsettings.json` hacia `dotnet user-secrets`.
- Se validaron los 16 casos de prueba mediante la colección de Postman, incluyendo pruebas de autorización (`401`, `403`) y pruebas de resiliencia cuando un microservicio dependiente está apagado.

---

## 3. Fuentes Consultadas

1. **Microsoft Learn – Introduction to Identity on ASP.NET Core:** https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity
2. **Microsoft Learn – Configure JWT bearer authentication in ASP.NET Core:** https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication
3. **Microsoft Learn – Safe storage of app secrets in development in ASP.NET Core (User Secrets):** https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets
4. **Google Identity – Verify the Google ID token on your server side:** https://developers.google.com/identity/gsi/web/guides/verify-google-id-token
5. **Microsoft Learn – Entity Framework Core Migrations Overview:** https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/

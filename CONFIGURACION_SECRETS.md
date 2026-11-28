# Configuración de User Secrets - AA01 Seguridad Distribuida

Para evitar subir claves, contraseñas o API Keys al repositorio de Git, este proyecto utiliza **dotnet user-secrets** en entorno de desarrollo. Cada microservicio tiene su propio almacenamiento local de secretos en `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`.

## Valores requeridos por microservicio

| Clave | Auth.Api | Usuarios.Api | Notificaciones.Api | Descripción |
| :--- | :---: | :---: | :---: | :--- |
| `Jwt:Secret` | Sí | Sí | No | Clave simétrica para firmar y validar tokens JWT (mínimo 32 caracteres) |
| `ServicioInterno:ApiKey` | Sí | Sí | Sí | API Key compartida (`X-Api-Key`) para comunicación interna entre microservicios |
| `Admin:Email` | Sí | No | No | Correo del usuario administrador inicial (seeder) |
| `Admin:Password` | Sí | No | No | Contraseña del usuario administrador inicial |
| `Google:ClientId` | Sí | No | No | Client ID de OAuth 2.0 obtenido en Google Cloud Console |
| `Google:ClientSecret` | Sí | No | No | Client Secret de OAuth 2.0 obtenido en Google Cloud Console |
| `Smtp:Usuario` | No | No | Sí | Correo Gmail usado para enviar notificaciones |
| `Smtp:Password` | No | No | Sí | Contraseña de aplicación (App Password) de Gmail |

---

## Comandos para configurar los User Secrets

Ejecutar los siguientes comandos en PowerShell desde la carpeta de cada proyecto:

### 1. Auth.Api

```powershell
cd "C:\Users\LUIS TUQUINGA\source\repos\DISTR-4AM-B1-AA01-SeguridadDistribuida-TuquingaLuis\Auth.Api"
dotnet user-secrets init
dotnet user-secrets set "Jwt:Secret" "<TU_SECRETO_JWT_MIN_32_CHARS>"
dotnet user-secrets set "ServicioInterno:ApiKey" "<TU_API_KEY_INTERNA>"
dotnet user-secrets set "Admin:Email" "admin@sistema.com"
dotnet user-secrets set "Admin:Password" "<TU_PASSWORD_ADMIN>"
dotnet user-secrets set "Google:ClientId" "<TU_GOOGLE_CLIENT_ID>"
dotnet user-secrets set "Google:ClientSecret" "<TU_GOOGLE_CLIENT_SECRET>"
```

### 2. Usuarios.Api

```powershell
cd "C:\Users\LUIS TUQUINGA\source\repos\DISTR-4AM-B1-AA01-SeguridadDistribuida-TuquingaLuis\Usuarios.Api"
dotnet user-secrets init
dotnet user-secrets set "Jwt:Secret" "<TU_SECRETO_JWT_MIN_32_CHARS>"
dotnet user-secrets set "ServicioInterno:ApiKey" "<TU_API_KEY_INTERNA>"
```

### 3. Notificaciones.Api

```powershell
cd "C:\Users\LUIS TUQUINGA\source\repos\DISTR-4AM-B1-AA01-SeguridadDistribuida-TuquingaLuis\Notificaciones.Api"
dotnet user-secrets init
dotnet user-secrets set "Smtp:Usuario" "<TU_CORREO_GMAIL>"
dotnet user-secrets set "Smtp:Password" "<TU_APP_PASSWORD_GMAIL>"
dotnet user-secrets set "ServicioInterno:ApiKey" "<TU_API_KEY_INTERNA>"
```

---

## Verificar secretos configurados

Para comprobar qué secretos tiene guardados un proyecto:

```powershell
dotnet user-secrets list
```

## Cómo obtener las credenciales de Google OAuth

1. Ir a [Google Cloud Console](https://console.cloud.google.com/).
2. Crear un proyecto nuevo o seleccionar uno existente.
3. En **APIs y servicios > Pantalla de consentimiento de OAuth**, configurar como tipo **Externo** y agregar tu correo como usuario de prueba.
4. En **APIs y servicios > Credenciales > Crear credenciales > ID de cliente de OAuth**.
5. Tipo de aplicación: **Aplicación web**.
6. En **URIs de redireccionamiento autorizados**, agregar:
   - `http://localhost:5100/api/auth/google-callback`
   - `http://localhost:5100/signin-google`
7. Copiar el **Client ID** y **Client Secret** y guardarlos con `dotnet user-secrets set` en `Auth.Api`.

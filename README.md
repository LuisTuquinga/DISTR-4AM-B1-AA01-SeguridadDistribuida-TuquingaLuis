# AA01: Sistema Distribuido de Autenticación y Seguridad

**Carrera:** Desarrollo de Software  
**Materia:** Aplicaciones Distribuidas – Unidad 1 – AA01  
**Estudiante:** Luis Tuquinga  

---

## Descripción

Implementación del módulo distribuido de autenticación, seguridad y gestión de usuarios mediante 3 microservicios independientes en **ASP.NET Core Web API (.NET 9)** y **SQL Server**, cada uno con su propia base de datos (sin compartir `DbContext` ni claves foráneas entre bases). La comunicación entre servicios se realiza vía HTTP/JSON utilizando `IHttpClientFactory`.

---

## Arquitectura

```
               Navegador / Postman
                        │
        ┌───────────────┼───────────────┐
        ▼               ▼               ▼
    Auth.Api       Usuarios.Api   Notificaciones.Api
  Puerto: 5100     Puerto: 5200     Puerto: 5300
  BD: AuthDB       BD: UsuariosDB   BD: NotificacionesDB
        │                               ▲
        └───────── HTTP / JSON ─────────┘
         (X-Api-Key / IHttpClientFactory)
```

- **Auth.Api (`AuthDB`):** Registro, login local, bloqueo por intentos fallidos, JWT firmado, roles (`Cliente`, `Administrador`), recuperación de contraseña, Google / OpenID Connect y administración de cuentas.
- **Usuarios.Api (`UsuariosDB`):** Creación interna de perfiles, consulta/edición de perfil propio con validación de propietario mediante JWT e historial de cambios.
- **Notificaciones.Api (`NotificacionesDB`):** Envío real de correos por SMTP (Gmail) y registro de envíos sin almacenar tokens de recuperación.

---

## Bases de Datos y Migraciones

El script inicial para crear las bases de datos está en [`BaseDatos_AA01.sql`](./BaseDatos_AA01.sql).  
Las tablas se generan aplicando las migraciones de Entity Framework Core en cada proyecto:

```powershell
# En Auth.Api
dotnet ef database update

# En Usuarios.Api
dotnet ef database update

# En Notificaciones.Api
dotnet ef database update
```

---

## Configuración de Secretos (User Secrets)

Por seguridad, ninguna contraseña ni clave privada se guarda en el repositorio. Antes de ejecutar localmente, configurar `dotnet user-secrets` en cada proyecto:

**Auth.Api:**
```powershell
cd Auth.Api
dotnet user-secrets set "Jwt:Secret" "<CLAVE_SECRETA_JWT_MIN_32_CHARS>"
dotnet user-secrets set "ServicioInterno:ApiKey" "<API_KEY_INTERNA>"
dotnet user-secrets set "Admin:Email" "admin@sistema.com"
dotnet user-secrets set "Admin:Password" "<PASSWORD_ADMIN>"
dotnet user-secrets set "Google:ClientId" "<GOOGLE_CLIENT_ID>"
dotnet user-secrets set "Google:ClientSecret" "<GOOGLE_CLIENT_SECRET>"
```

**Usuarios.Api:**
```powershell
cd Usuarios.Api
dotnet user-secrets set "Jwt:Secret" "<CLAVE_SECRETA_JWT_MIN_32_CHARS>"
dotnet user-secrets set "ServicioInterno:ApiKey" "<API_KEY_INTERNA>"
```

**Notificaciones.Api:**
```powershell
cd Notificaciones.Api
dotnet user-secrets set "Smtp:Usuario" "<CORREO_GMAIL>"
dotnet user-secrets set "Smtp:Password" "<APP_PASSWORD_GMAIL>"
dotnet user-secrets set "ServicioInterno:ApiKey" "<API_KEY_INTERNA>"
```

---

## Ejecución y Puertos

| Microservicio | URL Base | Swagger |
| :--- | :--- | :--- |
| **Auth.Api** | `http://localhost:5100` | `http://localhost:5100/swagger` |
| **Usuarios.Api** | `http://localhost:5200` | `http://localhost:5200/swagger` |
| **Notificaciones.Api** | `http://localhost:5300` | `http://localhost:5300/swagger` |

Para probar el acceso con Google desde el navegador: `http://localhost:5100/index.html` (configurando en Google Cloud Console la URI de redirección `http://localhost:5100/signin-google`).

---

## Pruebas en Postman

La colección y el entorno sin secretos se encuentran en la carpeta `postman/`:
- [`AA01_SeguridadDistribuida.postman_collection.json`](./postman/AA01_SeguridadDistribuida.postman_collection.json)
- [`AA01_Environment.postman_environment.json`](./postman/AA01_Environment.postman_environment.json)

---

## Registro de Uso de IA y Fuentes

- Documento Word: [`Registro_Uso_IA_TuquingaLuis_AA01.docx`](./Registro_Uso_IA_TuquingaLuis_AA01.docx)
- Documento PDF: [`Registro_Uso_IA_TuquingaLuis_AA01.pdf`](./Registro_Uso_IA_TuquingaLuis_AA01.pdf)

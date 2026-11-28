-- ==========================================================
-- Script de creación de bases de datos - AA01 Seguridad Distribuida
-- Autor: Luis Tuquinga
-- Materia: Diseño de Arquitecturas Distribuidas - 4AM-B1
-- ==========================================================

-- Crear la base de datos para Auth.Api (autenticación y usuarios)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AuthDB')
BEGIN
    CREATE DATABASE AuthDB;
    PRINT 'Base de datos AuthDB creada correctamente.';
END
ELSE
    PRINT 'AuthDB ya existe.';
GO

-- Crear la base de datos para Usuarios.Api (perfiles)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'UsuariosDB')
BEGIN
    CREATE DATABASE UsuariosDB;
    PRINT 'Base de datos UsuariosDB creada correctamente.';
END
ELSE
    PRINT 'UsuariosDB ya existe.';
GO

-- Crear la base de datos para Notificaciones.Api (correos)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'NotificacionesDB')
BEGIN
    CREATE DATABASE NotificacionesDB;
    PRINT 'Base de datos NotificacionesDB creada correctamente.';
END
ELSE
    PRINT 'NotificacionesDB ya existe.';
GO

-- ==========================================================
-- NOTA IMPORTANTE:
-- Las tablas NO se crean manualmente aquí.
-- Cada microservicio usa Entity Framework Core con Code-First migrations.
-- Para crear las tablas, ejecuta en cada proyecto:
--
--   dotnet ef migrations add InitialCreate
--   dotnet ef database update
--
-- Auth.Api       → crea tablas en AuthDB
--   (AspNetUsers, AspNetRoles, AspNetUserRoles, IdentidadesExternas, etc.)
--
-- Usuarios.Api   → crea tablas en UsuariosDB
--   (Perfiles)
--
-- Notificaciones.Api → crea tablas en NotificacionesDB
--   (RegistroNotificaciones)
--
-- Ver README.md para instrucciones completas.
-- ==========================================================

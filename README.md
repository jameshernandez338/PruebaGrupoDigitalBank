# Sistema de Gestion de Usuarios

Aplicacion por capas (Clean Architecture + SOLID) para registrar, consultar, modificar y eliminar usuarios.

**Tecnologias:** .NET Framework 4.8.1, ASP.NET WebForms, WCF, SQL Server.

## Estructura

| Proyecto | Capa | Descripcion |
|---|---|---|
| `Prueba.Web` | Presentacion | Paginas "Usuario" y "Usuario consulta" |
| `Prueba.Services` | Negocios | Servicio WCF (Agregar, Modificar, Consultar, Eliminar) |
| `Prueba.Application` | Casos de uso | Reglas de negocio |
| `Prueba.Domain` | Dominio | Entidades e interfaces |
| `Prueba.Infrastructure` | Datos | Acceso a SQL Server (ADO.NET) |
| `Prueba.Contracts` | Contrato | Contrato WCF y DTOs |
| `Database` | Datos | Scripts SQL |

## Puesta en marcha

1. Ejecutar en SQL Server, en orden, los scripts de `Database\`:
   `01_CrearBaseDatos.sql`, `02_Tabla_Usuario.sql`, `03_sp_Usuario_CRUD.sql`.
2. Ajustar la cadena de conexion `UsuariosDb` en `Prueba.Services\Web.config`.
3. Verificar que la direccion del servicio en `Prueba.Web\Web.config` coincida con el puerto de `Prueba.Services` (por defecto `50111`).
4. En Visual Studio, configurar como proyectos de inicio `Prueba.Services` y `Prueba.Web`, y ejecutar.

## Documentacion

La documentacion detallada (arquitectura, flujos, configuracion y componentes) esta en la carpeta [`Docs`](Docs/Arquitectura_Sistema_Usuarios.pdf).

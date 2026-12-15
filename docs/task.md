# Estado de Tareas — ApiPersonas

## Completado

- **Organización:** documentación dividida en `README.md` (raíz), `docs/arquitecture.md`, `docs/user.md` y `docs/task.md`; pruebas HTTP movidas a `test/ApiPersonas.http`.
- **Configuración y DI:** cadenas de conexión en `appsettings.json` leídas vía `IConfiguration` en `MysqlConnection` y `SqlServerConnection`; `JwtService` (`IJwtService`) configurado con `Jwt` de `appsettings.json`.
- **Seguridad y Autenticación (JWT):** esquema `JwtBearer` activo en `Program.cs`; `POST /auth/login` genera y retorna el token JWT; endpoints de `PersonaController` y `UsuarioController` protegidos con `[Authorize]`, manteniendo `POST /usuario` público para registro.
- **Repositorios y Validaciones:** corregidos parámetros SQL en `MysqlUsuarioRepository`, manejo de `null`/`DBNull` y campos nullable en MySQL/SQL Server, validaciones de entrada, `409 Conflict` en usuario duplicado, `404 Not Found` consistente y `try-catch` sin exponer detalles internos.
- **Frontend (`wwwroot/`):** login conectado a `POST /auth/login` con guardado de token en `localStorage`, peticiones de `crud.js` con cabecera `Authorization: Bearer <token>`, redirección en `401`, cierre de sesión (`#btnLogout`) y correcciones de contraste/padding en HTML.

## Pendiente antes de despliegue

- [ ] Compilar y ejecutar pruebas de integración (`dotnet build`, `dotnet run` y `test/ApiPersonas.http`) en el entorno con `.NET 10 SDK` y base de datos activa.
- [ ] Agregar capturas de pantalla reales en `docs/img/` para `docs/user.md`.
- [ ] Restringir CORS y mover credenciales (`ConnectionStrings`, `Jwt:Key`) a variables de entorno o user-secrets fuera de desarrollo.

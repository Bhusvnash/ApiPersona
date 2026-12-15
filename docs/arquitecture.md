# Arquitectura de la API y Flujo de Datos

---

## Estructura por Capas

El proyecto sigue una arquitectura por capas con **Inyección de Dependencias (DI)** y el patrón **Repository**:

```text
ApiPersonas/
├── Controllers/       # Entrada HTTP, validación y códigos de estado
├── Models/            # Entidad Persona y DTOs GetUsuario / SendUsuario
├── Repositories/      # Interfaces (IPersonaRepository, IUsuarioRepository) e implementaciones MySQL / SQL Server
├── services/          # Conexiones DB (IConfiguration), JwtService (IJwtService) y Encoder (BCrypt)
├── wwwroot/           # Cliente web (login y CRUD de personas)
├── test/              # Colección de peticiones HTTP (ApiPersonas.http)
└── docs/              # Documentación del proyecto
```

### Responsabilidad de cada capa

1. **Controllers (`Controllers/`):**
   - `AuthController`: autentica credenciales en `POST /auth/login` y emite el token JWT mediante `IJwtService`.
   - `UsuarioController`: CRUD de usuarios; `POST /usuario` es público para registro y hashea la contraseña con `Encoder.HashPassword()`. El resto requiere `[Authorize]`.
   - `PersonaController`: CRUD completo de personas protegido con `[Authorize]` (excepto `GET /index`, que sirve `wwwroot/app/index.html`).
2. **Models (`Models/`):**
   - `Persona`: clase con `Id`, `Nombre` y `Telefono`.
   - `GetUsuario(string Nombre, string Pass)`: record de entrada para registro, actualización y login.
   - `SendUsuario(long Id, string Nombre)`: record de salida que nunca expone la contraseña ni su hash.
3. **Repositories (`Repositories/`):**
   - Desacoplan la lógica HTTP del motor SQL usando `IPersonaRepository` e `IUsuarioRepository`.
   - Todas las consultas usan parámetros SQL (`@id`, `@nombre`, `@telefono`, `@pass`) con ADO.NET.
4. **Services (`services/`):**
   - `MysqlConnection` y `SqlServerConnection`: leen `ConnectionStrings:MySql` y `ConnectionStrings:SqlServer` desde `IConfiguration`.
   - `JwtService` (`IJwtService`): genera tokens HS256 usando `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience` y `Jwt:ExpireMinutes`.
   - `Encoder`: encapsula `BCrypt.Net.BCrypt.HashPassword` y `Verify`.

### Cambio de motor de base de datos

En [Program.cs](../Program.cs), reemplaza los registros de DI según el motor que utilices:

```csharp
// MySQL (activo por defecto)
builder.Services.AddScoped<IPersonaRepository, MysqlPersonaRepository>();
builder.Services.AddScoped<IUsuarioRepository, MysqlUsuarioRepository>();

// SQL Server
builder.Services.AddScoped<IPersonaRepository, SqlServerPersonaRepository>();
builder.Services.AddScoped<IUsuarioRepository, SqlServerUsuarioRepository>();
```

---

## Flujo de Datos

### 1. Registro y Login (Emisión de JWT)

```mermaid
sequenceDiagram
    autonumber
    actor Cliente as Cliente / Frontend
    participant Auth as AuthController
    participant Repo as IUsuarioRepository
    participant Enc as Encoder (BCrypt)
    participant Jwt as IJwtService
    participant DB as Base de Datos

    Cliente->>Auth: POST /auth/login { nombre, pass }
    Auth->>Repo: GetByNombreAsync(nombre)
    Repo->>DB: SELECT id FROM usuario WHERE nombre = @nombre
    DB-->>Repo: id (o null)
    Auth->>Repo: GetPassAsync(id)
    Repo->>DB: SELECT pass FROM usuario WHERE id = @id
    DB-->>Repo: hash BCrypt
    Auth->>Enc: VerifyPassword(pass, hash)
    Enc-->>Auth: true / false
    alt Credenciales validas
        Auth->>Jwt: GenerateToken(SendUsuario)
        Jwt-->>Auth: token JWT (HS256)
        Auth-->>Cliente: 200 OK { token, usuario }
    else Datos invalidos o incorrectos
        Auth-->>Cliente: 400 Bad Request / 401 Unauthorized
    end
```

### 2. Petición Protegida (CRUD `/persona`)

```mermaid
flowchart LR
    A["Cliente envia HTTP + Header Authorization: Bearer token"] --> B["Middleware JwtBearer"]
    B -- "Token invalido o ausente" --> C["401 Unauthorized"]
    B -- "Token valido" --> D["PersonaController"]
    D -- "Datos invalidos" --> E["400 Bad Request"]
    D -- "OK" --> F["IPersonaRepository"]
    F --> G["MysqlConnection / SqlServerConnection"]
    G --> H[("Base de Datos")]
    H --> F --> D --> I["200 OK / 201 Created / 204 NoContent / 404 NotFound"]
```

---

## Endpoints de la API

### Auth y Vistas

| Método | Ruta | Auth | Request / Notas | Respuestas |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/` | Público | Redirige a `/auth/login.html` | `302` |
| `GET` | `/index` | Público | Sirve `wwwroot/app/index.html` | `200`, `404` |
| `POST` | `/auth/login` | Público | `{ "nombre": "...", "pass": "..." }` | `200 { token, usuario }`, `400`, `401`, `500` |

### Usuarios (`/usuario`)

| Método | Ruta | Auth | Request | Respuestas |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/usuario` | Público | `{ "nombre": "...", "pass": "..." }` | `201 SendUsuario`, `400`, `409`, `500` |
| `GET` | `/usuario` | Bearer JWT | — | `200 SendUsuario[]`, `401`, `500` |
| `GET` | `/usuario/{id}` | Bearer JWT | — | `200 SendUsuario`, `400`, `401`, `404`, `500` |
| `PUT` | `/usuario/{id}` | Bearer JWT | `{ "nombre": "...", "pass": "..." }` | `200`, `400`, `401`, `404`, `500` |
| `DELETE` | `/usuario/{id}` | Bearer JWT | — | `204`, `400`, `401`, `404`, `500` |

### Personas (`/persona`)

| Método | Ruta | Auth | Request | Respuestas |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/persona` | Bearer JWT | — | `200 Persona[]`, `401`, `500` |
| `GET` | `/persona/{id}` | Bearer JWT | — | `200 Persona`, `400`, `401`, `404`, `500` |
| `POST` | `/persona` | Bearer JWT | `{ "nombre": "...", "telefono": "..." }` | `201 Persona`, `400`, `401`, `500` |
| `PUT` | `/persona/{id}` | Bearer JWT | `{ "id": 1, "nombre": "...", "telefono": "..." }` | `204`, `400`, `401`, `404`, `500` |
| `DELETE` | `/persona/{id}` | Bearer JWT | — | `204`, `400`, `401`, `404`, `500` |

---

## Esquema de Base de Datos

### MySQL

```sql
CREATE DATABASE IF NOT EXISTS db_personas;
USE db_personas;

CREATE TABLE IF NOT EXISTS personas (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL,
    telefono VARCHAR(10) NULL
);

CREATE TABLE IF NOT EXISTS usuario (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL UNIQUE,
    pass VARCHAR(255) NOT NULL
);
```

### SQL Server

```sql
CREATE DATABASE db_personas;
GO
USE db_personas;
GO

CREATE TABLE personas (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(150) NOT NULL,
    telefono NVARCHAR(10) NULL
);
GO

CREATE TABLE usuario (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(150) NOT NULL UNIQUE,
    pass NVARCHAR(255) NOT NULL
);
GO
```

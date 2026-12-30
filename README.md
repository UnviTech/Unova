<div align="center">

<h1><img src="docs/logo.svg" alt="Unova" width="640"></h1>

**Gestión de bibliotecas: catálogo, ejemplares, ubicaciones, reservas e inventarios.**

API REST en ASP.NET Core y aplicación web en Blazor.

<br>

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)

![EF Core](https://img.shields.io/badge/EF_Core-10.0-6C3483?style=flat-square&logo=dotnet&logoColor=white)
![Identity](https://img.shields.io/badge/ASP.NET-Identity-0078D4?style=flat-square&logo=dotnet&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?style=flat-square&logo=jsonwebtokens&logoColor=white)
![AutoMapper](https://img.shields.io/badge/AutoMapper-17-BE1E2D?style=flat-square)
![Scalar](https://img.shields.io/badge/Docs-Scalar%20%2F%20OpenAPI-1A1A1A?style=flat-square&logo=openapiinitiative&logoColor=white)
![License](https://img.shields.io/badge/Licencia-Todos_los_derechos_reservados-555555?style=flat-square)
![Last commit](https://img.shields.io/github/last-commit/unai-dev/Unova?style=flat-square&label=último%20commit)

</div>

---

## 📑 Contenido

- [✨ Características](#-características)
- [🏗️ Arquitectura](#️-arquitectura)
- [🗃️ Modelo de datos](#️-modelo-de-datos)
- [🔄 Ciclo de vida de una reserva](#-ciclo-de-vida-de-una-reserva)
- [🔐 Autenticación y roles](#-autenticación-y-roles)
- [📡 Endpoints](#-endpoints)
- [🚀 Puesta en marcha](#-puesta-en-marcha)
- [⚙️ Configuración](#️-configuración)
- [🌍 Traducciones](#-traducciones)
- [❗ Gestión de errores](#-gestión-de-errores)
- [🗺️ Roadmap](#️-roadmap)
- [📄 Licencia](#-licencia)

---

## ✨ Características

| | |
|---|---|
| 📖 **Catálogo** | Libros, autores, categorías e idiomas, con validación de ISBN y códigos únicos. |
| 🏷️ **Ejemplares y ubicaciones** | Cada libro tiene ejemplares físicos ubicados por pasillo, estantería y columna, con límite de capacidad por ubicación. |
| 📅 **Reservas** | Un ejemplar solo puede tener **una reserva activa**, garantizado por un índice único en base de datos aunque lleguen peticiones simultáneas. |
| ⏰ **Caducidad automática** | Un servicio en segundo plano marca como expiradas las reservas no recogidas a tiempo (3 días). |
| 📊 **Inventarios** | Recuento de ejemplares totales, activos, inactivos, reservados y disponibles por libro. |
| 📤 **Exportación** | Libros, ejemplares, ubicaciones, categorías y autores en Excel o CSV, solo para administradores. |
| 🔐 **Seguridad** | JWT + ASP.NET Identity, con roles **usuario** y **admin**. Solo los administradores pueden exportar datos y crear usuarios. Las reservas se asignan siempre al usuario del token. |
| 👤 **Baja lógica** | Los usuarios no se borran: se dan de baja y pueden reactivarse, sin perder su historial. |
| 🌍 **Multiidioma** | Interfaz, avisos y mensajes de error en español e inglés, según el idioma de cada usuario. |
| 🖥️ **Aplicación web** | Frontend en Blazor con catálogo y reservas para usuarios, y panel de administración. Tema claro y oscuro, adaptado a móvil. |
| 📘 **Documentación interactiva** | OpenAPI + Scalar para probar la API desde el navegador. |

---

## 🏗️ Arquitectura

Arquitectura por capas, donde cada proyecto tiene una única responsabilidad:

```mermaid
flowchart LR
    B([🖥️ Navegador]) -->|Cookie cifrada| WEB[Unova.Web]
    WEB -->|HTTP + JWT| API
    C([Otros clientes]) -->|HTTP + JWT| API

    subgraph API["Unova.API"]
        direction TB
        CT[Controllers] --- MW[Middleware de errores]
    end

    subgraph APP["Unova.App"]
        direction TB
        SV[Services] --- DTO[DTOs + AutoMapper]
        SV --- BG[Background services]
    end

    subgraph INF["Unova.Infrastructure"]
        direction TB
        DB[UnovaDbContext] --- CF[Configuraciones + Migraciones]
    end

    subgraph DOM["Unova.Domain"]
        EN[Entidades · Enums · Excepciones]
    end

    API --> APP --> INF --> SQL[(SQL Server)]
    APP -.-> DOM
    INF -.-> DOM
```

<details>
<summary>📁 <b>Estructura de carpetas</b></summary>

```
Unova
├── Unova.API              → Punto de entrada: controladores, middleware y Program.cs
│   ├── Controllers
│   └── Middlewares
├── Unova.Web              → Frontend Blazor (Interactive Server + MudBlazor). Solo habla con la API
│   ├── Components         → Páginas, layout y componentes compartidos
│   └── Services           → Cliente de la API, sesión, tema y fechas
├── Unova.Contracts        → DTOs, respuestas y textos, compartidos por la API y el frontend
│   └── Resources          → Textos en español (Texts.resx) e inglés (Texts.en.resx)
├── Unova.App              → Lógica de negocio
│   ├── BackgroundServices → Caducidad de reservas
│   ├── Contracts          → Interfaces de los servicios
│   ├── MappingProfiles    → Perfiles de AutoMapper
│   └── Services
├── Unova.Infrastructure   → Acceso a datos
│   ├── Configurations     → Fluent API de EF Core
│   └── Migrations
└── Unova.Domain           → Entidades, enums y excepciones
```

</details>

---

## 🗃️ Modelo de datos

```mermaid
erDiagram
    AUTHOR   ||--o{ BOOK      : escribe
    CATEGORY ||--o{ BOOK      : clasifica
    BOOK     ||--o{ COPY      : tiene
    LOCATION ||--o{ COPY      : almacena
    COPY     ||--o{ BOOKING   : "se reserva en"
    USER     ||--o{ BOOKING   : realiza
    BOOK     ||--o{ INVENTORY : "se inventaría en"
    USER     ||--o{ INVENTORY : registra
    LANGUAGE ||--o{ USER      : "idioma de"

    BOOK {
        string Title
        string ISBN UK
        int Stock
        datetime PublicationAt
    }
    COPY {
        string Code UK
        bool IsActive
    }
    LOCATION {
        string Code UK
        string Aisle
        string Shelf
        string Column
        int Limit
    }
    BOOKING {
        datetime StartTime
        datetime PickupDeadline
        enum Status
    }
    USER {
        string Email
        string CIF
        bool IsActive
    }
    INVENTORY {
        int Total
        int AvailableCopies
        int ReservedCopies
    }
```

> 💡 Todas las entidades comparten `ID`, `IsActive`, `CreatedAt` y `UpdatedAt`.

---

## 🔄 Ciclo de vida de una reserva

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Active : POST /api/bookings
    Active --> Expired : Vence el plazo de recogida (3 días)
    Active --> Cancelled : Cancelación (PUT /api/bookings/{id})
    Expired --> [*]
    Cancelled --> [*]
```

- 📌 **Inicio:** si no se indica `startTime`, la reserva empieza en 1 hora. Debe estar entre ahora y un mes después.
- ⏳ **Plazo:** el usuario tiene **3 días** desde el inicio para recogerla (`PickupDeadline`).
- 🤖 **Caducidad:** `BookingExpirationService` revisa las reservas cada minuto. Además, al reservar un ejemplar se caduca en el momento su reserva vencida, si la tiene.
- 🚫 **Cancelación:** solo se pueden cancelar reservas activas. El ejemplar queda libre y la reserva se conserva en el historial como `Cancelled`.
- 🛡️ **Concurrencia:** un índice único filtrado (`CopyID` donde `Status = Active`) impide dos reservas activas del mismo ejemplar.

---

## 🔐 Autenticación y roles

La API usa **JWT Bearer**. Obtén el token con `POST /api/auth/login` y envíalo en cada petición:

```http
Authorization: Bearer <token>
```

| Acción | 👤 Usuario | 🛡️ Admin |
|---|:---:|:---:|
| Registrarse e iniciar sesión | ❌ | ✅ |
| Consultar el catálogo (libros, ejemplares, autores, categorías, idiomas, ubicaciones, direcciones) | ✅ | ✅ |
| Exportar libros, ejemplares, ubicaciones, categorías y autores a Excel o CSV | ❌ | ✅ |
| Crear, editar y eliminar en el catálogo | ❌ | ✅ |
| Editar su propio nombre de usuario e idioma | ✅ | ✅ |
| Reservar, ver y cancelar **sus** reservas | ✅ | ✅ |
| Ver y cancelar reservas de **otros** | ❌ | ✅ |
| Eliminar reservas | ❌ | ✅ |
| Listar, ver detalle, crear, editar, dar de baja y reactivar usuarios | ❌ | ✅ |
| Inventarios | ❌ | ✅ |
| Conceder y retirar el rol admin | ❌ | ✅ |

> [!NOTE]
> **Primer administrador:** se crea junto con la base de datos, con `ADMIN_EMAIL` y `ADMIN_PASSWORD`. En `Development` es `admin@unova.local` / `Admin123!`. En una instalación nueva estos valores son **imprescindibles**: sin un primer admin nadie puede crear cuentas. Si ya existe algún administrador, no se crea otro.
>
> Si `ADMIN_EMAIL` corresponde a un usuario ya registrado, la API le asigna el rol admin al arrancar.

> [!IMPORTANT]
> Los permisos viajan dentro del token. Tras conceder o retirar el rol admin, el usuario debe **volver a iniciar sesión**.

---

## 📡 Endpoints

> 🔓 público · 🔑 usuario autenticado · 🛡️ solo admin

<details>
<summary>🔐 <b>Auth</b> · <code>/api/auth</code></summary>

| Método | Ruta | Acceso | Descripción |
|---|---|:---:|---|
| `POST` | `/api/auth/register` | 🛡️ | Crea un usuario (solo administradores) |
| `POST` | `/api/auth/login` | 🔓 | Inicia sesión y devuelve el token |
| `POST` | `/api/auth/admin/add` | 🛡️ | Concede el rol admin |
| `POST` | `/api/auth/admin/remove` | 🛡️ | Retira el rol admin (nunca al último admin activo) |

</details>

<details>
<summary>👤 <b>Usuarios</b> · <code>/api/users</code></summary>

| Método | Ruta | Acceso | Descripción |
|---|---|:---:|---|
| `GET` | `/api/users` | 🛡️ | Lista usuarios |
| `GET` | `/api/users/page` | 🛡️ | Usuarios por páginas |
| `GET` | `/api/users/me` | 🔑 | Datos del usuario autenticado |
| `GET` | `/api/users/{id}` | 🛡️ | Usuario por ID |
| `GET` | `/api/users/detail/{id}` | 🛡️ | Detalle con reservas e inventarios |
| `POST` | `/api/users` | 🛡️ | Crea un usuario |
| `PUT` | `/api/users/me` | 🔑 | Edita el nombre de usuario y el idioma propios |
| `PUT` | `/api/users/{id}` | 🛡️ | Edita un usuario (el email no se puede cambiar) |
| `DELETE` | `/api/users/{id}` | 🛡️ | Baja lógica del usuario |
| `POST` | `/api/users/reactivate/{id}` | 🛡️ | Reactiva un usuario dado de baja |

</details>

<details>
<summary>📅 <b>Reservas</b> · <code>/api/bookings</code></summary>

| Método | Ruta | Acceso | Descripción |
|---|---|:---:|---|
| `GET` | `/api/bookings` | 🛡️ | Todas las reservas |
| `GET` | `/api/bookings/page` | 🛡️ | Reservas por páginas |
| `GET` | `/api/bookings/me` | 🔑 | Reservas del usuario autenticado |
| `GET` | `/api/bookings/user/{userID}` | 🛡️ | Reservas de un usuario |
| `GET` | `/api/bookings/{id}` | 🔑 | Reserva por ID (propietario o admin) |
| `GET` | `/api/bookings/detail/{id}` | 🔑 | Detalle con ejemplar y usuario (propietario o admin) |
| `POST` | `/api/bookings` | 🔑 | Reserva un ejemplar |
| `PUT` | `/api/bookings/{id}` | 🔑 | Cancela una reserva activa sin borrarla (propietario o admin) |
| `DELETE` | `/api/bookings/{id}` | 🛡️ | Elimina una reserva y la quita del historial |

</details>

<details>
<summary>📖 <b>Catálogo</b> · libros, ejemplares, autores, categorías, idiomas, ubicaciones y direcciones</summary>

Todos siguen el mismo patrón:

| Método | Ruta | Acceso | Descripción |
|---|---|:---:|---|
| `GET` | `/api/{recurso}` | 🔑 | Listado |
| `GET` | `/api/{recurso}/page` | 🔑 | Listado por páginas |
| `GET` | `/api/{recurso}/{id}` | 🔑 | Elemento por ID |
| `GET` | `/api/{recurso}/detail/{id}` | 🔑 | Detalle con sus relaciones |
| `POST` | `/api/{recurso}` | 🛡️ | Crear |
| `PUT` | `/api/{recurso}/{id}` | 🛡️ | Editar |
| `DELETE` | `/api/{recurso}/{id}` | 🛡️ | Eliminar (si no tiene datos relacionados) |

> `GET /api/languages` es 🔑 solo para usuarios autenticados, y `GET /api/languages/detail/{id}` es 🛡️ solo admin, porque incluye usuarios.

**Recursos:** `books` · `copies` · `authors` · `categories` · `languages` · `locations` · `addresses`

</details>

<details>
<summary>📊 <b>Inventarios</b> · <code>/api/inventories</code></summary>

| Método | Ruta | Acceso | Descripción |
|---|---|:---:|---|
| `GET` | `/api/inventories` | 🛡️ | Listado |
| `GET` | `/api/inventories/page` | 🛡️ | Listado por páginas |
| `GET` | `/api/inventories/{id}` | 🛡️ | Inventario por ID |
| `GET` | `/api/inventories/detail/{id}` | 🛡️ | Detalle con libro y usuario |
| `POST` | `/api/inventories` | 🛡️ | Hace el recuento de un libro |
| `DELETE` | `/api/inventories/{id}` | 🛡️ | Eliminar |

</details>

<details>
<summary>📤 <b>Exportación</b> · <code>/api/export</code></summary>

| Método | Ruta | Acceso | Descripción |
|---|---|:---:|---|
| `GET` | `/api/export/excel/{entity}` | 🔑 | Excel de una entidad |
| `GET` | `/api/export/csv/{entity}` | 🔑 | CSV de una entidad (separado por `;`, UTF-8) |

**Entidades:** `books` · `copies` · `locations` · `categories` · `authors`

</details>

<details>
<summary>📄 <b>Paginación</b> · <code>/api/{recurso}/page</code></summary>

| Parámetro | Por defecto | Descripción |
|---|:---:|---|
| `page` | `1` | Número de página |
| `pageSize` | `25` | Registros por página, 100 como máximo |

Los registros salen del más reciente al más antiguo.

`GET /api/books/page?page=2&pageSize=25` devuelve:

```json
{
  "items": [ … ],
  "total": 60,
  "page": 2,
  "pageSize": 25
}
```

</details>

---

## 🚀 Puesta en marcha

### 📋 Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server (Express, LocalDB o completo)
- Herramienta de EF Core:

  ```bash
  dotnet tool install --global dotnet-ef
  ```

### 1️⃣ Clonar el repositorio

```bash
git clone https://github.com/unai-dev/Unova.git
cd Unova
```

### 2️⃣ Configurar los secretos

Guarda la cadena de conexión y la clave JWT con **user-secrets**, fuera del repositorio:

```bash
dotnet user-secrets init --project Unova.API
dotnet user-secrets set "ConnectionStrings:UNOVA_CS" "Server=(localdb)\MSSQLLocalDB;Database=UnovaDEV;Integrated Security=True;TrustServerCertificate=True" --project Unova.API
dotnet user-secrets set "KEY_JWT" "<clave-larga-y-aleatoria-de-al-menos-32-caracteres>" --project Unova.API
dotnet user-secrets set "ADMIN_EMAIL" "<tu-email>" --project Unova.API
dotnet user-secrets set "ADMIN_PASSWORD" "<tu-contraseña>" --project Unova.API
```

### 3️⃣ Crear la base de datos

```bash
dotnet ef database update --project Unova.Infrastructure --startup-project Unova.API
```

Se crean las tablas y se cargan los datos iniciales: idiomas, 3 autores, 3 categorías y el usuario administrador.

Los idiomas están en `Unova.Infrastructure/Seed/languages.json`. Al ejecutar el comando se añaden los que falten.

### 4️⃣ Ejecutar

La API y la web son dos procesos. Arranca cada uno en su terminal:

```bash
dotnet run --project Unova.API --launch-profile http
```

```bash
dotnet run --project Unova.Web --launch-profile http
```

En Visual Studio, configura `Unova.API` y `Unova.Web` como proyectos de inicio múltiples, los dos con el mismo perfil (`http` o `https`).

| | URL |
|---|---|
| 🖥️ Web | `http://localhost:6700` |
| 🌐 API | `http://localhost:6600` |
| 📘 Scalar | `http://localhost:6600/scalar` |
| 📄 OpenAPI | `http://localhost:6600/openapi/v1.json` |

> [!TIP]
> Scalar y OpenAPI solo están disponibles en el entorno `Development`.

---

## ⚙️ Configuración

| Clave | Obligatoria | Descripción |
|---|:---:|---|
| `ConnectionStrings:UNOVA_CS` | ✅ | Cadena de conexión a SQL Server |
| `KEY_JWT` | ✅ | Clave de firma de los tokens (HMAC-SHA256) |
| `ADMIN_EMAIL` | ➖ | Email del administrador por defecto. Si ya está registrado, recibe el rol admin al arrancar |
| `ADMIN_PASSWORD` | ➖ | Contraseña del administrador por defecto. Sin ella no se crea. Solo se usa al crearlo |

En `Unova.Web`:

| Clave | Obligatoria | Descripción |
|---|:---:|---|
| `Api:BaseUrl` | ✅ | Dirección de la API. Por defecto, `https://localhost:6600` |
| `TimeZone` | ➖ | Zona horaria de la biblioteca. Por defecto, `Europe/Madrid` |

> [!CAUTION]
> No subas claves reales al repositorio. Usa user-secrets en local y variables de entorno en producción.

---

## 🌍 Traducciones

Los textos de la web y los mensajes de la API están en `Unova.Contracts/Resources`: `Texts.resx` (español) y `Texts.en.resx` (inglés). Los que no tienen traducción salen en español.

- **Web:** usa el idioma del perfil o, sin sesión, el del navegador.
- **API:** usa la cabecera `Accept-Language`. Sin ella, responde en español.

Para añadir un idioma, crea su `Texts.<código>.resx` e inclúyelo en `LanguageRules.CULTURES` y en `languages.json`.

---

## ❗ Gestión de errores

Todos los errores devuelven el mismo formato:

```json
{
  "StatusCode": 404,
  "Message": "El libro con ID 99 no existe"
}
```

| Código | Cuándo |
|:---:|---|
| `400` | Datos no válidos o regla de negocio incumplida |
| `401` | Sin token, token no válido o usuario dado de baja |
| `403` | Sin permisos para la acción |
| `404` | El recurso no existe |
| `500` | Error inesperado (se devuelve un mensaje genérico y el detalle queda en el log) |

---

## 🗺️ Roadmap

- [x] Catálogo, ejemplares y ubicaciones
- [x] Reservas con control de concurrencia
- [x] Caducidad automática de reservas
- [x] Roles usuario y admin
- [x] Baja lógica y reactivación de usuarios
- [ ] Tests automáticos (xUnit + `WebApplicationFactory`)
- [x] Endpoints de edición (`PUT`)
- [x] Frontend en Blazor
- [x] Exportación a Excel y CSV
- [ ] Préstamo y devolución de ejemplares
- [x] Cancelar reservas sin borrarlas (estado `Cancelled`)
- [ ] Bloqueo de cuenta tras varios intentos fallidos
- [x] Paginación en los listados

---

## 📄 Licencia

© 2026 Unai Villar López. **Todos los derechos reservados.** Código publicado solo para consulta como portfolio. Consulta [`LICENSE.txt`](LICENSE.txt).

<div align="center">

<br>

Hecho con ❤️ y ☕ por **[unai-dev](https://github.com/unai-dev)**

</div>

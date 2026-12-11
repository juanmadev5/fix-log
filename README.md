# fix_log

Aplicación de gestión para técnicos y prestadores de servicios. Permite registrar clientes, reportes de trabajo y gastos operativos, con datos completamente aislados por usuario.

El repositorio contiene dos proyectos independientes:

- **`fix-log-api/`** — backend ASP.NET Core 10, siguiendo arquitectura vertical por funcionalidad.
- **`fix_log/`** — frontend Flutter (Windows, Linux, Android, iOS), siguiendo la arquitectura UI/Domain/Data (MVVM).

## Screenshots

<table>
  <tr>
    <td align="center"><b>Clientes</b></td>
    <td align="center"><b>Gastos</b></td>
    <td align="center"><b>Reportes</b></td>
  </tr>
  <tr>
    <td><img src="assets/screenshot1.png" width="220" alt="Lista de clientes"/></td>
    <td><img src="assets/screenshot2.png" width="220" alt="Lista de gastos"/></td>
    <td><img src="assets/screenshot3.png" width="220" alt="Lista de reportes"/></td>
  </tr>
  <tr>
    <td align="center"><b>Nuevo cliente</b></td>
    <td align="center"><b>Nuevo gasto</b></td>
    <td align="center"><b>Nuevo reporte</b></td>
  </tr>
  <tr>
    <td><img src="assets/screenshot4.png" width="220" alt="Formulario nuevo cliente"/></td>
    <td><img src="assets/screenshot5.png" width="220" alt="Formulario nuevo gasto"/></td>
    <td><img src="assets/screenshot6.png" width="220" alt="Formulario nuevo reporte"/></td>
  </tr>
  <tr>
    <td align="center" colspan="3"><b>Selector de cliente con búsqueda</b></td>
  </tr>
  <tr>
    <td colspan="3" align="center"><img src="assets/screenshot7.png" width="220" alt="Selector de cliente con búsqueda"/></td>
  </tr>
</table>

## Stack

| Capa     | Tecnología                                                |
| -------- | ---------------------------------------------------------- |
| Backend  | ASP.NET Core 10 (arquitectura vertical por funcionalidad), EF Core, PostgreSQL |
| Frontend | Flutter 3, flutter_bloc (Cubit), GetIt, go_router         |
| Auth     | JWT + BCrypt                                              |
| Docs     | Swagger UI (OpenAPI)                                       |

## Funcionalidades

- Registro e inicio de sesión con JWT.
- CRUD de clientes con historial de reportes asociados.
- CRUD de reportes con estado de completado y pago, costo y fecha.
- CRUD de gastos operativos con precio unitario y cantidad.
- Modo oscuro / claro.
- Datos completamente aislados por usuario (autorización verificada por recurso en cada operación).

## Arquitectura

### Backend — arquitectura vertical por funcionalidad

El backend tiene un proyecto ejecutable en `fix-log-api/src/Api`. Cada funcionalidad agrupa su controller, contratos HTTP, validadores, operaciones y acceso a datos. Los controllers reciben las operaciones por constructor. La paginación, las excepciones y el contexto de EF Core se comparten entre funcionalidades.

Puntos clave del diseño:

- **Manejo de errores centralizado**: un único `IExceptionHandler` (`GlobalExceptionHandler`) mapea cada excepción de dominio a una respuesta `ProblemDetails` (RFC 7807) con un código estable (`CUSTOMER_NOT_FOUND`, `EMAIL_ALREADY_REGISTERED`, etc.) — nunca hay `try/catch` repartido por controllers o servicios.
- **Logging estructurado** con Serilog: cada evento conserva sus propiedades (`UserId`, `CustomerId`, ...) y sale por consola como una línea legible (`[hora nivel] CorrelationId origen: mensaje`). Cada request deja un único evento con método, ruta, status, duración y usuario. Un `X-Correlation-Id` se genera (o se reutiliza si el cliente lo manda) y se adjunta a cada línea de log de la request.
- **Migraciones con DbUp**, no con EF Core Migrations — ver la sección [Migraciones](#migraciones-dbup) más abajo.
- **Versionado de API por URL** (`/api/v1/...`).
- **Autorización por recurso**: cada operación verifica que el recurso pertenezca al usuario autenticado antes de leerlo o modificarlo (incluyendo relaciones cruzadas, como que un reporte solo pueda apuntar a un cliente propio).

### Frontend — UI / Domain / Data (MVVM)

La UI se organiza **por feature** (vertical); `domain/` y `data/` se organizan **por tipo** (en capas):

```text
View  →  ViewModel (Cubit)  →  Repository  →  Service
```

- **`ui/`** — una carpeta por feature (`auth/`, `customer/`, `expense/`, `report/`, `home/`), cada una con `view_models/` (el Cubit + su estado, que actúa como ViewModel) y `widgets/` (las pantallas, que son "tontas": solo layout y binding al estado del Cubit). `ui/core/` tiene el tema, los widgets compartidos y las strings.
- **`domain/`** — modelos de dominio (`Customer`, `Expense`, `Report`, `AuthResponse`) y excepciones (`AppException`).
- **`data/`** — `network/` (el `ApiClient` HTTP compartido), `services/` (un adaptador por feature contra la API, con interfaz abstracta + implementación HTTP) y `repositories/` (interfaz abstracta + implementación, la única fuente de verdad para cada tipo de dato).
- **`core/`** (fuera de `ui/domain/data`) — composición de dependencias (`GetIt`), configuración de rutas (`go_router`), logger y el error boundary global de la app.

Puntos clave del diseño:

- **Un ViewModel nunca depende de un Service directamente** — solo del `Repository` (abstracto). El `AuthRepository`, por ejemplo, es quien decide guardar el token en el `ApiClient` tras un login exitoso; el `AuthCubit` ni sabe que `ApiClient` existe.
- **Toda dependencia inyectada tiene una interfaz** desde la primera implementación (los 4 `Repository` y los 4 `Service` del frontend).
- **La capa de datos es la única que toca excepciones "crudas"** (HTTP, sockets) — las mapea a un `AppException` tipado con un código estable antes de que le llegue a un Cubit.
- **Error boundary global** (`FlutterError.onError`, `PlatformDispatcher.instance.onError`, `ErrorWidget.builder`) para que un error inesperado nunca deje la app en una pantalla en blanco.
- **Responsive**: las pantallas de lista y de formulario usan `LayoutBuilder` para limitar el ancho del contenido en ventanas grandes (desktop/tablet) en vez de estirarlo de punta a punta.

## Estructura del repositorio

```text
fix-log/
├── docker-compose.yml     # API y PostgreSQL para desarrollo local
├── .env.example           # Opciones del entorno de desarrollo
├── assets/                # Screenshots de este README
├── fix-log-api/           # Backend ASP.NET Core
│   ├── fix-log-api.slnx
│   ├── Dockerfile
│   ├── tests/Api.Tests/    # xUnit y PostgreSQL con Testcontainers
│   └── src/Api/
│       ├── Features/      # Auth, Customers, Expenses y Reports
│       ├── Middleware/
│       ├── Persistence/   # AppDbContext
│       ├── Shared/        # HTTP, errores y paginación
│       ├── db/migration/  # Scripts SQL de DbUp
│       └── Program.cs
└── fix_log/                # App Flutter
    └── lib/
        ├── core/            # DI (GetIt), router, logger, error boundary
        ├── ui/
        │   ├── core/        # Tema, widgets compartidos, strings
        │   ├── auth/
        │   ├── customer/
        │   ├── expense/
        │   ├── report/
        │   └── home/
        ├── domain/
        │   ├── models/
        │   └── exceptions/
        └── data/
            ├── network/
            ├── services/
            └── repositories/
```

## Levantar el proyecto

### Backend con Docker Compose

Desde la raíz, ejecutá `docker compose up --build -d`. Compose inicia PostgreSQL 16, espera a que esté listo y arranca la API, que aplica las migraciones. Abrí http://localhost:5167/swagger. Para detener ambos servicios y conservar los datos, ejecutá `docker compose down`.

Los puertos y credenciales de desarrollo se pueden personalizar copiando [.env.example](.env.example) a `.env`. El puerto local de PostgreSQL es 5433 y el de la API es 5167 por defecto.

### Backend sin Compose

Requiere .NET SDK 10 y PostgreSQL 16. Configurá la conexión y la firma JWT siguiendo la [guía de la API](fix-log-api/README.md). Desde `fix-log-api/`, ejecutá `dotnet run --project src/Api --launch-profile http`. La API escucha en `http://localhost:5167`.

Para empaquetar la API, ejecutá `docker build -t fix-log-api fix-log-api` desde la raíz. El contenedor escucha en el puerto 8080 y recibe la conexión a PostgreSQL y los ajustes JWT mediante variables de entorno.

### Migraciones (DbUp)

El schema de la base de datos se gestiona con **DbUp**, no con EF Core Migrations. Los scripts SQL versionados viven en `fix-log-api/src/Api/db/migration/` (`V001__*.sql`, `V002__*.sql`, ...) y se embeben en el assembly de la API al compilar.

- Con `RunMigrations: true`, la app aplica los scripts pendientes al arrancar, protegido por un advisory lock de Postgres.
- Para un cambio de schema: crear `V00N__descripcion.sql` con el siguiente número secuencial. Un script ya aplicado/mergeado **nunca se edita** — un cambio posterior es un script nuevo.
- El mapeo de EF Core (Fluent API, en la carpeta de cada funcionalidad) describe el schema que los scripts ya crearon, nunca lo genera. Una tabla o columna nueva necesita el script SQL y la configuración Fluent en el mismo cambio.

### Frontend

**Requisitos:** Flutter 3.47 o posterior y Dart 3.13 o posterior.

```bash
cd fix_log
flutter pub get
flutter run
```

Para apuntar a una API en otro host (por ejemplo, si el backend corre en otra máquina de la red):

```bash
flutter run --dart-define=API_BASE_URL=http://192.168.x.x:5167/api/v1
```

> En el emulador de Android, la app usa `10.0.2.2` por defecto para alcanzar el `localhost` del host.

## Verificación

Desde `fix-log-api/`, ejecutá `dotnet build`, `dotnet format --verify-no-changes` y `dotnet test` con Docker activo. Desde `fix_log/`, ejecutá `dart format --output=none --set-exit-if-changed lib test`, `flutter analyze` y `flutter test`.

## Documentación interactiva de la API

Con el backend corriendo, la UI de Swagger está disponible en:

```
http://localhost:5167/swagger
```

Genera la documentación a partir del OpenAPI real de los 4 controllers (rutas, parámetros, respuestas posibles por código de estado).

## Versionado

Todos los endpoints están versionados vía la URL (`/api/v1/...`). Un cambio que rompa el contrato existente (campo removido/renombrado, cambio de tipo o de semántica) se publicaría bajo `/api/v2/...`, manteniendo `v1` vivo hasta que los clientes migren.

## Endpoints

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| POST | `/api/v1/auth/register` | No | Registrar usuario (rate limited) |
| POST | `/api/v1/auth/login` | No | Iniciar sesión (rate limited) |
| GET | `/api/v1/customer?page=&page_size=` | Sí | Listar clientes (paginado) |
| GET | `/api/v1/customer/{id}` | Sí | Obtener cliente |
| POST | `/api/v1/customer` | Sí | Crear cliente |
| PUT | `/api/v1/customer/{id}` | Sí | Editar cliente |
| DELETE | `/api/v1/customer/{id}` | Sí | Eliminar cliente |
| GET | `/api/v1/expense?page=&page_size=` | Sí | Listar gastos (paginado) |
| GET | `/api/v1/expense/{id}` | Sí | Obtener gasto |
| POST | `/api/v1/expense` | Sí | Crear gasto |
| PUT | `/api/v1/expense/{id}` | Sí | Editar gasto |
| DELETE | `/api/v1/expense/{id}` | Sí | Eliminar gasto |
| GET | `/api/v1/report?page=&page_size=` | Sí | Listar reportes (paginado) |
| GET | `/api/v1/report/{id}` | Sí | Obtener reporte |
| POST | `/api/v1/report` | Sí | Crear reporte |
| PUT | `/api/v1/report/{id}` | Sí | Editar reporte |
| DELETE | `/api/v1/report/{id}` | Sí | Eliminar reporte |

Los endpoints de listado aceptan `page` (default `1`) y `page_size` (default `20`, máximo `100`), y devuelven `{ items, page, page_size, total_count, total_pages }`.

Los endpoints marcados con **Sí** requieren el header `Authorization: Bearer <token>`. El token se obtiene en `/api/v1/auth/login` o `/api/v1/auth/register`.

## Manejo de errores

Todo error de la API devuelve el mismo shape (RFC 7807 `ProblemDetails`, con un `code` estable agregado):

```json
{
  "status": 404,
  "title": "CUSTOMER_NOT_FOUND",
  "detail": "Customer 42 was not found.",
  "code": "CUSTOMER_NOT_FOUND"
}
```

Los errores de validación (422) agregan además un array `errors` con `{ field, message }` por cada campo inválido. Cada respuesta incluye un header `X-Correlation-Id` (generado si el cliente no lo envía) que identifica la request en los logs estructurados del servidor.

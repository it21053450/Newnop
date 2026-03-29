# FlowDesk — Task Board

> A full-stack Kanban task-board application built with **ASP.NET Core 9** and **React 19**.  
> Create projects, manage tasks across a three-column board, collaborate with team members, and track progress end-to-end.

---

## Table of Contents

1. [Tech Stack](#tech-stack)
2. [Prerequisites](#prerequisites)
3. [Getting Started](#getting-started)
   - [1 · Clone the repo](#1--clone-the-repo)
   - [2 · Backend API](#2--backend-api)
   - [3 · Frontend](#3--frontend)
   - [4 · Run the tests](#4--run-the-tests)
4. [Environment & Configuration](#environment--configuration)
5. [API Reference](#api-reference)
6. [Architecture](#architecture)
7. [Design Decisions](#design-decisions)
8. [Trade-offs & Known Limitations](#trade-offs--known-limitations)
9. [Project Structure](#project-structure)

---

## Tech Stack

| Layer | Technology | Version |
|---|---|---|
| API framework | ASP.NET Core | 9.0 |
| ORM | Entity Framework Core | 9.0 |
| Database | SQL Server LocalDB | — |
| Authentication | JWT Bearer + BCrypt | — |
| Object mapping | AutoMapper | 14.0 |
| API docs | Swagger / OpenAPI (Swashbuckle) | 6.9 |
| Testing | xUnit + FluentAssertions + Moq | 2.9 / 8.9 / 4.20 |
| Frontend framework | React + TypeScript | 19 / 5.9 |
| Build tool | Vite | 8.0 |
| UI component library | Material UI (MUI) | 7 |
| Animation | Framer Motion | 12 |
| Routing | React Router | 7 |
| HTTP client | Axios | 1.14 |

---

## Prerequisites

Make sure the following are installed before you begin:

| Tool | Min version | Download / install |
|---|---|---|
| .NET SDK | 9.0 | https://dotnet.microsoft.com/download |
| Node.js | 20 LTS | https://nodejs.org/ |
| SQL Server LocalDB | any | Ships with [Visual Studio](https://visualstudio.microsoft.com/) or install [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) |
| `dotnet-ef` global tool | 9.0 | `dotnet tool install --global dotnet-ef` |

Verify everything is in place:

```bash
dotnet --version        # 9.x.x
node --version          # v20.x.x or higher
dotnet ef --version     # 9.x.x
sqllocaldb info         # should list at least "MSSQLLocalDB"
```

---

## Getting Started

### 1 · Clone the repo

```bash
git clone <repository-url>
cd Newnop
```

---

### 2 · Backend API

```bash
cd Backend/FlowDesk.Api
dotnet run --launch-profile http
```

**What happens on first run:**
- EF Core connects to `(localdb)\mssqllocaldb` and creates the `FlowDesk` database automatically.
- All pending migrations are applied — no manual `dotnet ef database update` needed.
- The API starts on **http://localhost:5050**.
- Swagger UI is available at **http://localhost:5050/swagger**.

> **Stale database?** If you ran a previous version of the project and hit a schema conflict, drop and recreate:
> ```bash
> dotnet ef database drop --force
> dotnet run --launch-profile http
> ```

---

### 3 · Frontend

Open a **separate terminal** (keep the API running):

```bash
cd Frontend
npm install
npm run dev
```

The React app starts at **http://localhost:5173** (Vite may use 5174 or 5175 if 5173 is occupied — check your terminal output).

> The CORS policy already allows ports **5173, 5174, and 5175** so any of those will connect correctly.

**Create your first account** by visiting `/register`. The very first user automatically receives the **Admin** role, giving them visibility over all projects.

---

### 4 · Run the tests

```bash
cd Backend
dotnet test --verbosity normal
```

Expected: **21 tests — all passed**.

The test suite exercices the service layer in isolation using:
- **EF Core InMemory** provider (no real database required)
- **Moq** for mocking repository interfaces
- **FluentAssertions** for readable assertions

---

## Environment & Configuration

All backend settings live in `Backend/FlowDesk.Api/appsettings.json`.

```jsonc
{
  "ConnectionStrings": {
    // SQL Server LocalDB — change this to any SQL Server connection string for staging/prod
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FlowDesk;Trusted_Connection=True;"
  },
  "Jwt": {
    "Key": "FlowDesk-SuperSecret-JWT-SigningKey-2026-MustBe32CharsOrMore!",
    "Issuer": "FlowDesk.Api",
    "Audience": "FlowDesk.Client",
    "ExpiryHours": "24"
  },
  "Cors": {
    // Comma-separated list of React dev-server origins
    "AllowedOrigin": "http://localhost:5173,http://localhost:5174,http://localhost:5175"
  }
}
```

**For production**, override the JWT key and connection string via environment variables or a secrets manager — never commit real secrets.

The frontend API base URL is hardcoded in `Frontend/src/api/client.ts`:

```typescript
baseURL: 'http://localhost:5050/api'
```

Change this if you deploy the backend to a different host/port.

---

## API Reference

All endpoints except `/api/auth/*` require a `Bearer` JWT token in the `Authorization` header.

A [Postman collection](./FlowDesk.postman_collection.json) is included at the root of the repo — import it directly to explore every endpoint.

### Auth

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | — | Register a new user |
| `POST` | `/api/auth/login` | — | Login and receive a JWT token |

**Register request body:**
```json
{ "name": "Alice Smith", "email": "alice@example.com", "password": "secret123" }
```

**Login response** returns `{ token, email, name, role, expiresAt }`.

---

### Projects

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/projects` | ✓ | List projects visible to the caller |
| `POST` | `/api/projects` | ✓ | Create a project (caller becomes owner) |
| `GET` | `/api/projects/{id}` | ✓ | Get project details + member list |
| `PUT` | `/api/projects/{id}` | ✓ Owner / Admin | Update name or description |
| `DELETE` | `/api/projects/{id}` | ✓ Owner / Admin | Delete project + all tasks |
| `POST` | `/api/projects/{id}/members/{userId}` | ✓ Owner / Admin | Add a member |
| `DELETE` | `/api/projects/{id}/members/{userId}` | ✓ Owner / Admin | Remove a member |

---

### Tasks

Tasks are nested under their project: `/api/projects/{projectId}/tasks/...`

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/projects/{pid}/tasks` | ✓ | List tasks (filterable, sortable, paginated) |
| `POST` | `/api/projects/{pid}/tasks` | ✓ | Create a task |
| `GET` | `/api/projects/{pid}/tasks/{id}` | ✓ | Get task detail |
| `PUT` | `/api/projects/{pid}/tasks/{id}` | ✓ | Update task fields |
| `PATCH` | `/api/projects/{pid}/tasks/{id}/status` | ✓ | Change task status |
| `POST` | `/api/projects/{pid}/tasks/{id}/archive` | ✓ | Archive a completed/cancelled task |
| `POST` | `/api/projects/{pid}/tasks/{id}/unarchive` | ✓ | Restore an archived task |
| `DELETE` | `/api/projects/{pid}/tasks/{id}` | ✓ | Permanently delete a task |

**Task list query parameters:**

| Parameter | Type | Default | Description |
|---|---|---|---|
| `status` | int | — | Filter by status (0=ToDo, 1=InProgress, 2=Done, 3=Cancelled) |
| `priority` | int | — | Filter by priority (0=Low, 1=Medium, 2=High, 3=Critical) |
| `assigneeId` | guid | — | Filter by assigned user |
| `isArchived` | bool | `false` | Include archived tasks |
| `sortBy` | string | `createdAt` | Field to sort by |
| `sortDescending` | bool | `false` | Reverse sort order |
| `page` | int | `1` | Page number |
| `pageSize` | int | `20` | Results per page (max 100) |

---

### Users  *(Admin-only)*

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/users` | ✓ Admin | List all registered users |
| `GET` | `/api/users/me` | ✓ | Get the current user's profile |

---

## Architecture

```
┌────────────────────────────────────────────────────────────────┐
│  React 19 (Vite · TypeScript)                                  │
│  MUI 7 · Framer Motion ─── Axios ──────────────────────────┐  │
└────────────────────────────────────────────────────────────│──┘
                                                             │ HTTP / JSON
┌────────────────────────────────────────────────────────────│──┐
│  ASP.NET Core 9                                            │  │
│                                                            ▼  │
│  Controllers  ──►  Service Layer  ──►  Repository Layer       │
│  (HTTP in/out)     (business rules)    (EF Core queries)      │
│                                            │                  │
│                                            ▼                  │
│                                    AppDbContext                │
│                                    (EF Core 9)                │
└────────────────────────────────────────────────────────────│──┘
                                                             │
                                             ┌───────────────▼───────────────┐
                                             │  SQL Server LocalDB            │
                                             │  Database: FlowDesk            │
                                             │  Tables: Users, Projects,      │
                                             │  Tasks, ProjectMembers         │
                                             └───────────────────────────────┘
```

### Request lifecycle

1. React sends an HTTP request with the JWT `Bearer` token.
2. ASP.NET Core validates the token via `JwtBearerMiddleware`.
3. The request reaches a **Controller**, which validates and extracts the DTO.
4. The Controller calls the **Service layer**, which enforces all business rules (access control, status transitions, etc.).
5. The Service calls a **Repository** interface for database operations.
6. The **Repository** executes EF Core queries against SQL Server.
7. Results are mapped back to response DTOs via **AutoMapper** and returned as a typed `ApiResponse<T>`.

---

## Design Decisions

### Layered architecture with repository pattern

**Decision:** Controller → Service → Repository, each layer communicating through interfaces.

**Why:** This keeps business logic out of controllers and out of data-access code, making each layer independently testable. The test suite mocks repository interfaces with Moq and uses the EF Core InMemory provider to exercise services with zero real-database dependency.

---

### Unified `ApiResponse<T>` envelope

Every endpoint returns the same wrapper:

```json
{
  "success": true,
  "data": { ... },
  "message": "Registration successful.",
  "errors": []
}
```

**Why:** The frontend can always destructure `data.data` without per-endpoint branching, and error messages arrive in a consistent, displayable shape.

---

### Status machine enforced server-side

Allowed transitions:

```
ToDo  ──► InProgress ──► Done ──► Cancelled
  └──────────────────────────► Cancelled
  ◄─── (InProgress can go back to ToDo)
```

**Why:** Preventing illegal moves at the service layer means the UI never needs to guard against an out-of-sequence state. Bad transitions return a `400 Bad Request` with a clear message.

---

### Archiving vs. deletion

Tasks are archived (soft-delete flag) rather than deleted when completed or cancelled. Deletion is a separate, explicit action.

**Why:** Preserves audit history. Archived tasks are filtered out of default board queries (`isArchived=false` default) but remain queryable. This lets admins review the full history of a project without clutter.

---

### Role-based access control

| Role | Capabilities |
|---|---|
| **Admin** (first registered user) | Full access to every project, task, and user |
| **Member** (everyone else) | Sees only projects they own or belong to |

Project owners and Admins can manage members and delete projects. Task creators and assignees (or Admins) can modify tasks.

**Why:** Simple two-role model covers the full collaboration surface for a task board without the overhead of a configurable RBAC system.

---

### Pagination built-in from the start

All list endpoints accept `page` / `pageSize` and return `totalCount`, `totalPages`, `hasNextPage`, `hasPreviousPage`.

**Why:** Retrofitting pagination onto an existing API breaks consumers. Starting paginated means the frontend always uses paged responses and the API stays scalable.

---

### Authentication stored in localStorage

JWTs are stored in `localStorage` and attached to every request by an Axios request interceptor. A 401 response interceptor clears the token and redirects to `/login`.

**Why:** Simple to implement for a development context. The trade-off (XSS exposure) is acknowledged — production deployments should use `httpOnly` cookies instead.

---

### SQL Server + EF Core migrations

The database schema is managed entirely by EF Core migrations. The API applies pending migrations automatically on startup (`context.Database.Migrate()`).

**Why:** Zero manual setup — anyone who clones the repo and runs `dotnet run` gets a fully migrated database without a separate script step. Swapping to PostgreSQL requires only changing the connection string and EF Core provider package.

---

### Frontend: MUI + Framer Motion

The UI uses **Material UI 7** components with a custom indigo theme and **Framer Motion** for page and card animations.

**Decision:** Compose existing, accessible MUI primitives rather than write raw CSS from scratch.

**Why:** MUI handles accessibility (ARIA, keyboard navigation, focus management) out of the box. Framer Motion's declarative API keeps animation code co-located with the component rather than spread across CSS files.

---

## Trade-offs & Known Limitations

| Area | Trade-off made | Future improvement |
|---|---|---|
| **JWT storage** | `localStorage` for simplicity | `httpOnly` cookies to eliminate XSS risk |
| **Refresh tokens** | None — 24-hour expiry, then re-login required | Sliding refresh-token rotation |
| **No email verification** | Users are active immediately | Email confirmation flow with SMTP or SendGrid |
| **Password reset** | Not implemented | Secure token-based reset via email |
| **No real-time updates** | Board does not auto-refresh when another user changes a task | WebSocket or SignalR push |
| **Single-bundle frontend** | All code in one chunk (~700 kB minified) | Route-level code splitting with `React.lazy` |
| **Task comments / attachments** | Not implemented | Natural next feature on top of the existing task model |
| **LocalDB in production** | Not suitable for concurrent writes | Change connection string + provider to Azure SQL or PostgreSQL |
| **Secrets in appsettings.json** | Acceptable for local dev | Move to environment variables / Azure Key Vault for deployment |

---

## Project Structure

```
Newnop/
├── FlowDesk.postman_collection.json   # Import into Postman to explore every endpoint
├── README.md
│
├── Backend/
│   ├── FlowDesk.sln
│   ├── FlowDesk.Api/
│   │   ├── Controllers/               # HTTP layer — thin, no business logic
│   │   │   ├── AuthController.cs
│   │   │   ├── ProjectsController.cs
│   │   │   ├── TasksController.cs
│   │   │   └── UsersController.cs
│   │   ├── Data/
│   │   │   └── AppDbContext.cs        # EF Core DbContext + model configuration
│   │   ├── DTOs/                      # Request and response shapes (Auth, Projects, Tasks, Users, Common)
│   │   ├── Entities/                  # Domain entities (User, Project, TaskItem, ProjectMember)
│   │   ├── Enums/                     # TaskItemStatus, TaskPriority, UserRole
│   │   ├── Exceptions/                # Typed domain exceptions (NotFound, Forbidden, Conflict…)
│   │   ├── Middleware/
│   │   │   └── ExceptionHandlingMiddleware.cs  # Converts exceptions to RFC 7807 problem responses
│   │   ├── Migrations/                # EF Core migration files
│   │   ├── Mappings/
│   │   │   └── MappingProfile.cs      # AutoMapper entity → DTO projections
│   │   ├── Repositories/              # IXxxRepository interfaces + EF Core implementations
│   │   ├── Services/                  # Business logic (IXxxService + implementations)
│   │   ├── appsettings.json           # Connection string, JWT config, CORS origins
│   │   └── Program.cs                 # DI wiring, middleware pipeline
│   │
│   └── FlowDesk.Tests/
│       ├── Services/
│       │   ├── AuthServiceTests.cs    # Registration & login tests
│       │   ├── ProjectServiceTests.cs # Project CRUD + member management tests
│       │   └── TaskServiceTests.cs    # Task lifecycle & status-transition tests
│       └── TestDbContextFactory.cs    # Builds an isolated InMemory DbContext per test
│
└── Frontend/
    ├── index.html                     # Google Fonts (Inter, Plus Jakarta Sans) + global reset
    ├── vite.config.ts
    ├── tsconfig.json
    └── src/
        ├── main.tsx                   # React root + MUI ThemeProvider (custom indigo theme)
        ├── App.tsx                    # React Router route declarations
        ├── api/
        │   ├── client.ts              # Axios instance — base URL + JWT interceptors + 401 redirect
        │   ├── auth.ts                # register(), login()
        │   ├── projects.ts            # CRUD + addMember(), removeMember()
        │   ├── tasks.ts               # Full task lifecycle (create, update, status, archive, delete)
        │   └── users.ts               # getUsers(), getMe()
        ├── context/
        │   └── AuthContext.tsx        # Auth state + useAuth() hook
        ├── types/
        │   └── index.ts               # TypeScript interfaces mirroring backend DTOs
        ├── components/
        │   ├── Navbar.tsx             # Sticky MUI AppBar with user avatar + role badge
        │   ├── PrivateRoute.tsx       # Redirects unauthenticated users to /login
        │   ├── TaskCard.tsx           # Framer Motion animated task card with status/priority chips
        │   ├── CreateTaskModal.tsx    # MUI Dialog — create a task
        │   └── EditTaskModal.tsx      # MUI Dialog — edit an existing task
        └── pages/
            ├── LoginPage.tsx          # Animated login form with gradient background
            ├── RegisterPage.tsx       # Same design as Login
            ├── ProjectsPage.tsx       # Animated project grid with color-coded cards
            └── ProjectDetailPage.tsx  # Three-column Kanban board + member management panel
```


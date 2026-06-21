# 🚗 Fleet Management Web Application

A full-stack **Vehicle Fleet Management** application built for the programming test.
It covers secure authentication, a complete vehicle CRUD module, and a production-grade
data dashboard with search, column sorting and pagination.

| Layer | Technology |
| --- | --- |
| **Frontend** | Angular 22 (standalone components, signals, reactive forms) |
| **Backend** | ASP.NET Core 8 Web API (REST) |
| **ORM** | Entity Framework Core 8 — **Code-First** with migrations |
| **Database** | Microsoft SQL Server 2022 (via Docker) |
| **Auth** | JWT bearer tokens + **BCrypt** password hashing |

---

## 📋 Table of contents
1. [Architecture](#-architecture)
2. [Prerequisites](#-prerequisites)
3. [Quick start](#-quick-start)
4. [Default test credentials](#-default-test-credentials)
5. [Verifying password hashing](#-verifying-password-hashing-in-the-database)
6. [Feature checklist](#-feature-checklist)
7. [API reference](#-api-reference)
8. [Project structure](#-project-structure)

---

## 🏛 Architecture

```
┌──────────────────────┐      HTTPS/JSON      ┌───────────────────────┐      EF Core 8      ┌──────────────┐
│   Angular 22 SPA     │  ───────────────▶    │  ASP.NET Core 8 API   │  ───────────────▶   │  SQL Server  │
│  (localhost:4200)    │   JWT in header      │   (localhost:5000)    │   Code-First        │  (Docker)    │
└──────────────────────┘                      └───────────────────────┘                     └──────────────┘
```

- **Code-First**: the database schema is generated entirely from C# entity classes via EF Core migrations.
- On startup the API **applies pending migrations** and **seeds** a test user + sample vehicles automatically.
- Every vehicle endpoint is protected by JWT middleware; the Angular route guard mirrors this on the client.

---

## ✅ Prerequisites

You need the following installed:

| Tool | Version | Notes |
| --- | --- | --- |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | **8.0+** | Builds & runs the API |
| [Node.js](https://nodejs.org) | **20+** (tested on 24) | Runs the Angular app |
| [Angular CLI](https://angular.dev/tools/cli) | **22+** | `npm install -g @angular/cli` |
| [Docker](https://www.docker.com/) | any recent | Runs SQL Server with one command |

> **No Docker?** You can point the API at any existing SQL Server instance by editing the
> `DefaultConnection` string in [`backend/FleetManagement.Api/appsettings.json`](backend/FleetManagement.Api/appsettings.json).

---

## 🚀 Quick start

Run these **three steps** from the repository root. Use three terminals (or run the database detached).

### 1️⃣ Start the database (SQL Server in Docker)

```bash
docker compose up -d
```

This launches SQL Server 2022 on port **1433** with the SA password `Strong_Passw0rd!`.
Wait until `docker ps` shows the container as **healthy** (~30s on first run).

### 2️⃣ Start the backend API

```bash
cd backend/FleetManagement.Api
dotnet restore
dotnet run
```

The API starts on **http://localhost:5000**. On first run it will:
- create the `fleet_management` database and tables from the EF Core migration, and
- seed the test user and sample vehicles.

Swagger UI is available at **http://localhost:5000/swagger**.

### 3️⃣ Start the frontend

```bash
cd frontend
npm install
npm start
```

Open **http://localhost:4200** and sign in with the credentials below.

---

## 🔑 Default test credentials

A functional test user is seeded automatically:

| Email | Password |
| --- | --- |
| `admin@fleet.com` | `Password123!` |

> These are pre-filled on the login screen for convenience. You can also register a brand-new account.

---

## 🔐 Verifying password hashing in the database

Passwords are hashed with **BCrypt** before they ever reach the database — plaintext is never stored.
To inspect the raw hash directly:

```bash
docker exec -it fleet_mssql /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P 'Strong_Passw0rd!' -C \
  -Q "SELECT Name, Email, PasswordHash FROM fleet_management.dbo.Users;"
```

You will see a BCrypt hash such as `$2a$11$....` in the `PasswordHash` column, confirming
hashing compliance. (Any SQL Server GUI — Azure Data Studio, DataGrip, SSMS — works too.)

---

## 🔧 Configuration & security notes

- **JWT signing key** — for local development a placeholder key ships in `appsettings.json`.
  The app **refuses to start outside Development** if that placeholder is still in use, so in
  any real environment supply your own secret via an environment variable (config binding maps
  `Jwt:Key` → `JWT__KEY`):

  ```bash
  export JWT__KEY="a-strong-random-secret-of-at-least-32-characters"
  # or, for local dev without committing it:  dotnet user-secrets set "Jwt:Key" "<secret>"
  ```

  Keys shorter than 32 characters are rejected at startup.
- **Brute-force protection** — `/auth/login` and `/auth/register` are rate-limited to 10 requests
  per minute per IP; excess requests get `429 Too Many Requests`.
- **CORS / ports** — allowed origins live under `Cors:AllowedOrigins` in `appsettings.json`.

## 🎯 Feature checklist

### Part 1 — Authentication & Identity (30%)
- ✅ Clean **Registration** and **Login** screens
- ✅ Passwords hashed with **BCrypt** (`BCrypt.Net-Next`, work factor 11)
- ✅ **JWT** issued on login/registration, stored client-side; client also checks token **expiry**
- ✅ **Route guarding** — unauthenticated users are redirected to `/login` (server *and* client side)
- ✅ Raw hash viewable in the DB (see above)
- ✅ **Rate limiting** on `/auth/login` & `/auth/register` (10/min per IP → `429`) to blunt brute-force
- ✅ **Bonus** — logged-in user's name & email rendered in the nav header

### Part 2 — Vehicle CRUD (30%)
- ✅ All **10 required properties** (Make, Model, Year, Vehicle Type, Color, VIN, Mileage, Fuel Type, Status, Price)
- ✅ **Create** with client-side **and** server-side validation (17-char VIN format + uniqueness, positive numbers, valid year)
- ✅ **Read** in a clean, sortable data table
- ✅ **Update** via a modal editing form
- ✅ **Delete** behind an explicit confirmation dialog

### Part 3 — Search, Sort & Pagination (20%)
- ✅ **Global search** across Make, Model, Color and VIN (debounced)
- ✅ **Column sorting** on every column, ascending & descending
- ✅ **Pagination** with selectable page sizes (**6 / 12 / 24**)
- ✅ Graceful **empty-state** handling for no-result searches

---

## 📡 API reference

Base URL: `http://localhost:5000/api`

| Method | Endpoint | Auth | Description |
| --- | --- | --- | --- |
| `POST` | `/auth/register` | — | Create an account, returns JWT |
| `POST` | `/auth/login` | — | Authenticate, returns JWT |
| `GET`  | `/auth/me` | 🔒 | Current user profile |
| `GET`  | `/vehicles` | 🔒 | Paged/sorted/filtered list |
| `GET`  | `/vehicles/{id}` | 🔒 | Single vehicle |
| `POST` | `/vehicles` | 🔒 | Create vehicle |
| `PUT`  | `/vehicles/{id}` | 🔒 | Update vehicle |
| `DELETE` | `/vehicles/{id}` | 🔒 | Delete vehicle |

**List query parameters** (`GET /vehicles`):
`search`, `sortBy`, `sortDir` (`asc`/`desc`), `page`, `pageSize`.

Example: `GET /api/vehicles?search=toyota&sortBy=price&sortDir=desc&page=1&pageSize=6`

---

## 🗂 Project structure

```
programming_test/
├── docker-compose.yml            # SQL Server 2022
├── README.md
├── backend/
│   ├── global.json               # Pins the .NET 8 SDK
│   └── FleetManagement.Api/
│       ├── Controllers/          # AuthController, VehiclesController
│       ├── Data/                 # AppDbContext, DbSeeder, Migrations/
│       ├── DTOs/                 # Request/response contracts + validation
│       ├── Models/               # User, Vehicle, enums (EF entities)
│       ├── Services/             # AuthService, VehicleService, TokenService
│       └── Program.cs            # DI, JWT, CORS, Swagger, migrate+seed
└── frontend/
    └── src/app/
        ├── core/                 # models, services, guards, interceptor
        └── features/
            ├── auth/             # login, register
            └── vehicles/         # vehicle-list (dashboard), vehicle-form (modal)
```

---

## 🛠 Troubleshooting

- **SQL Server not healthy yet** — wait ~30s after `docker compose up -d`; check `docker ps`.
- **Port already in use** — change the API port in `backend/FleetManagement.Api/Properties/launchSettings.json`
  (and update `apiBaseUrl` in `frontend/src/environments/environment.ts`).
- **Reset the database** — `docker compose down -v` then `docker compose up -d` (re-seeds on next API start).

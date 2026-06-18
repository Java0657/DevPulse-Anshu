# DevPulse — Full-Stack Developer Portfolio Platform

**DevPulse** is a production-ready, full-stack portfolio application built to showcase backend and frontend skills in a real-world architecture. It includes a public portfolio website, a JWT-secured admin panel, REST APIs, real-time updates via SignalR, and analytics powered by SQL Server stored procedures.

> **Author:** Anshu  
> **Repository:** [github.com/Java0657/DevPulse-Anshu](https://github.com/Java0657/DevPulse-Anshu)

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Tech Stack](#tech-stack)
3. [Architecture](#architecture)
4. [Features](#features)
5. [Project Structure](#project-structure)
6. [Database Design](#database-design)
7. [API Endpoints](#api-endpoints)
8. [Real-Time (SignalR)](#real-time-signalr)
9. [Security](#security)
10. [Getting Started](#getting-started)
11. [Production Deployment](#production-deployment)
12. [Interview Highlights](#interview-highlights)

---

## Project Overview

Most portfolio sites are static HTML pages. **DevPulse is different** — it is a complete application:

| Layer | What It Does |
|-------|----------------|
| **Public Website** | Displays portfolio content (skills, projects, experience) loaded live from an API |
| **Admin Panel** | Secure dashboard to manage content and view analytics |
| **Backend API** | ASP.NET Core 8 REST API with JWT auth, middleware, and clean architecture |
| **Database** | SQL Server (production) or SQLite (development) with EF Core + stored procedures |

When an interviewer opens this project, they can see **both UI and backend depth** — not just a template website.

---

## Tech Stack

### Backend

| Technology | Purpose in This Project |
|------------|-------------------------|
| **ASP.NET Core 8** | Main Web API framework |
| **C#** | Primary backend language |
| **REST API** | All data exposed via HTTP endpoints |
| **JWT Authentication** | Secures admin routes and SignalR connections |
| **Entity Framework Core** | ORM for CRUD operations (Projects, Skills, Experience, Contact) |
| **ADO.NET** | Raw SQL access for analytics stored procedures |
| **SQL Server Stored Procedures** | Dashboard analytics queries (production) |
| **SignalR** | Live visitor count and instant contact notifications |
| **Middleware** | Exception handling, request logging, rate limiting, security headers |
| **Swagger / OpenAPI** | Interactive API documentation |
| **BCrypt** | Password hashing for admin users |
| **Async/Await** | Non-blocking database and I/O operations |

### Frontend

| Technology | Purpose in This Project |
|------------|-------------------------|
| **Angular 18** | SPA framework (standalone components) |
| **TypeScript** | Type-safe frontend code |
| **HTML5 / CSS3 / SCSS** | Responsive dark-theme UI |
| **HighCharts** | Skills chart (public site) and analytics dashboard (admin) |
| **RxJS** | API calls and reactive data flow |
| **Angular Router** | Public site + admin routes with auth guards |
| **HTTP Interceptor** | Automatically attaches JWT token to admin API calls |
| **@microsoft/signalr** | Real-time WebSocket connection to backend hub |

### Database & Tools

| Technology | Purpose |
|------------|---------|
| **SQL Server** | Production database |
| **SQLite** | Local development (no LocalDB required) |
| **Git / GitHub** | Version control |
| **Visual Studio / VS Code** | IDE |
| **Postman / Swagger** | API testing |
| **Docker** | Containerized deployment option |
| **IIS / Azure** | Production hosting options |

---

## Architecture

### Clean Architecture (3 Layers)

```
┌─────────────────────────────────────────────────────────────┐
│  DevPulse.Web (Angular 18)                                  │
│  Public Portfolio  │  Admin Panel  │  SignalR Client         │
└──────────────────────────┬──────────────────────────────────┘
                           │ HTTP / WebSocket
┌──────────────────────────▼──────────────────────────────────┐
│  DevPulse.API (ASP.NET Core 8)                              │
│  Controllers │ Middleware │ SignalR Hub │ JWT Auth          │
└──────────────────────────┬──────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────┐
│  DevPulse.Infrastructure                                    │
│  EF Core Repositories │ ADO.NET Analytics │ Services        │
└──────────────────────────┬──────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────┐
│  DevPulse.Core                                              │
│  Entities │ DTOs │ Interfaces │ Exceptions                    │
└──────────────────────────┬──────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────┐
│  Database (SQL Server / SQLite)                             │
└─────────────────────────────────────────────────────────────┘
```

### Dual Data Access Pattern (Important for Interviews)

| Operation | Technology | Why |
|-----------|------------|-----|
| CRUD (Create, Read, Update, Delete) | **EF Core** | Fast development, migrations, type safety |
| Analytics & Reports | **ADO.NET + Stored Procedures** | Optimized SQL, shows raw SQL skills |

This demonstrates that the developer can use **both ORM and raw SQL** where each fits best.

---

## Features

### Public Portfolio (http://localhost:4200)

| Section | Description | Data Source |
|---------|-------------|-------------|
| **Hero** | Name, title, intro, call-to-action buttons | Static config (`profile.constants.ts`) |
| **About** | Bio and skill category highlights | Static config |
| **Skills** | Proficiency bars + HighCharts column chart | `GET /api/skills` |
| **Projects** | Filterable project cards with tech tags | `GET /api/projects` |
| **Experience** | Work history timeline | `GET /api/experience` |
| **Contact** | Validated contact form | `POST /api/contact` |
| **Live Visitor Badge** | Shows how many users are online | SignalR `/hubs/live` |

### Admin Panel (http://localhost:4200/admin/login)

| Module | Description |
|--------|-------------|
| **Login** | JWT-based authentication |
| **Dashboard** | Stats cards + 3 charts (visitor trend, skill distribution, top projects) |
| **Projects** | Full CRUD — changes reflect on public site immediately |
| **Skills** | Full CRUD |
| **Experience** | Full CRUD |
| **Contact Inbox** | Read, mark as read, delete messages + real-time toast on new submission |

**Default dev credentials:** `admin` / `Admin@123` (change before production)

### Backend Capabilities

- JWT authentication with role-based authorization (`Admin` role)
- Custom exception handling middleware (returns consistent JSON errors)
- Request logging middleware (method, path, status, duration)
- Rate limiting on contact API (5 requests per 10 minutes per IP)
- Security headers (X-Frame-Options, nosniff, Referrer-Policy)
- Health check endpoint at `/health`
- Auto database seeding on first run
- Auto deployment of SQL stored procedures on startup (SQL Server)

---

## Project Structure

```
DevPulse-Anshu/
├── DevPulse.sln                    # Visual Studio solution
├── Dockerfile                      # Docker multi-stage build
├── docker-compose.yml              # SQL Server + API containers
├── scripts/
│   ├── publish.ps1                 # Windows publish script
│   └── publish.sh                  # Linux/macOS publish script
├── database/scripts/
│   ├── 001_InitialSchema.sql       # Manual SQL schema
│   └── 002_StoredProcedures.sql    # Analytics stored procedures
└── src/
    ├── DevPulse.Core/              # Domain layer
    │   ├── Entities/               # User, Project, Skill, Experience, etc.
    │   ├── DTOs/                   # Request/response models
    │   ├── Interfaces/             # Repository & service contracts
    │   └── Exceptions/             # Custom exceptions
    │
    ├── DevPulse.Infrastructure/    # Data access layer
    │   ├── Data/                   # DbContext, seeder, schema updater
    │   ├── Repositories/           # EF Core + ADO.NET repositories
    │   └── Services/               # Business logic services
    │
    ├── DevPulse.API/               # Presentation layer
    │   ├── Controllers/            # REST API endpoints
    │   ├── Hubs/                   # SignalR LiveVisitorHub
    │   ├── Middleware/             # Pipeline middleware
    │   ├── Services/               # RealtimeNotifierService
    │   └── wwwroot/                # Angular build (after publish)
    │
    └── DevPulse.Web/               # Angular 18 frontend
        └── src/app/
            ├── core/               # Services, guards, interceptors, models
            ├── layout/             # Header, footer
            ├── sections/           # Hero, skills, projects, etc.
            ├── admin/              # Admin panel pages
            └── pages/              # Home page
```

---

## Database Design

| Table | Description |
|-------|-------------|
| `Users` | Admin accounts (BCrypt password hash) |
| `Projects` | Portfolio projects with view count, publish status |
| `Skills` | Skills with category and proficiency level (0–100) |
| `Experiences` | Work history with dates and descriptions |
| `ContactMessages` | Contact form submissions |
| `SiteVisits` | Page visit tracking for analytics |

### Stored Procedures (SQL Server — Production Analytics)

| Procedure | Returns |
|-----------|---------|
| `sp_GetDashboardStats` | Total counts overview |
| `sp_GetProjectViewCounts` | Top projects by views |
| `sp_GetSkillDistribution` | Skills grouped by category |
| `sp_GetContactMessagesSummary` | Unread/today/week message counts |
| `sp_GetVisitorStatsByDate` | Daily visitor chart data |

---

## API Endpoints

### Authentication

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/login` | Public | Returns JWT token |

### Public Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/projects` | List published projects |
| GET | `/api/skills` | List all skills |
| GET | `/api/experience` | List work experience |
| POST | `/api/contact` | Submit contact form |
| POST | `/api/analytics/track` | Log page visit |
| GET | `/health` | Health check |

### Admin Endpoints (JWT Required)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET/POST/PUT/DELETE | `/api/projects` | Manage projects |
| GET/POST/PUT/DELETE | `/api/skills` | Manage skills |
| GET/POST/PUT/DELETE | `/api/experience` | Manage experience |
| GET/PATCH/DELETE | `/api/contact` | Manage messages |
| GET | `/api/analytics/dashboard` | Dashboard stats |
| GET | `/api/analytics/visitor-stats` | Visitor trend data |
| GET | `/api/analytics/skill-distribution` | Skill chart data |
| GET | `/api/analytics/project-views` | Top projects by views |

**Swagger UI:** `http://localhost:5000/swagger`

---

## Real-Time (SignalR)

**Hub URL:** `/hubs/live`

| Event | Direction | Description |
|-------|-----------|-------------|
| `VisitorCountUpdated` | Server → All clients | Broadcasts live online user count |
| `LiveStatsUpdated` | Server → All clients | Visitor count + total site visits |
| `NewContactMessage` | Server → Admin group | Instant alert when contact form is submitted |
| `JoinAdminGroup` | Client → Server | Admin joins notification group after JWT login |

WebSocket authentication uses JWT via `access_token` query parameter.

---

## Security

| Feature | Implementation |
|---------|----------------|
| Authentication | JWT Bearer tokens |
| Password storage | BCrypt hashing |
| Authorization | Role-based (`Admin` role) |
| Rate limiting | Contact API — 5 req / 10 min per IP |
| CORS | Configurable allowed origins |
| Security headers | X-Frame-Options, nosniff, Referrer-Policy |
| HSTS | Enabled in production |
| Swagger | Disabled in production by default |
| Input validation | Server-side validation on all DTOs |

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- SQL Server / LocalDB (production) — **or use built-in SQLite for development**

### Run Locally

**Terminal 1 — Backend API:**
```bash
cd DevPulse-Anshu
dotnet restore
dotnet run --project src/DevPulse.API --urls http://localhost:5000
```

**Terminal 2 — Angular Frontend:**
```bash
cd src/DevPulse.Web
npm install
npm start
```

| URL | Description |
|-----|-------------|
| http://localhost:4200 | Public portfolio |
| http://localhost:4200/admin/login | Admin panel |
| http://localhost:5000/swagger | API documentation |
| http://localhost:5000/health | Health check |

### Development Database

By default, **Development** uses **SQLite** (`devpulse.db`) — no SQL Server installation needed.

To use SQL Server locally, update `src/DevPulse.API/appsettings.Development.json`:
```json
{
  "Database": { "UseSqlite": false },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DevPulseDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Customize Your Profile

Edit `src/DevPulse.Web/src/app/core/constants/profile.constants.ts`:
```typescript
export const PROFILE = {
  name: 'Anshu',
  title: '.NET Full Stack Developer',
  email: 'your@email.com',
  github: 'https://github.com/Java0657',
  linkedin: 'https://linkedin.com/in/yourprofile',
  about: 'Your bio here...'
};
```

---

## Production Deployment

### Option 1: Publish Script (Recommended)

```powershell
# Stop any running ng serve first
.\scripts\publish.ps1
```

Output folder: `./publish/` — deploy to IIS, Azure, or any Windows/Linux host.

Set environment variables before running:
```
ConnectionStrings__DefaultConnection=<sql-server-connection>
JwtSettings__SecretKey=<32+ character secret>
AdminSettings__Password=<strong password>
Cors__AllowedOrigins__0=https://yourdomain.com
```

### Option 2: Docker

```bash
docker compose up --build
```

App runs at **http://localhost:8080**

### Option 3: IIS

1. Install [.NET 8 Hosting Bundle](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Run `publish.ps1`
3. Create IIS site pointing to `publish/` folder
4. Enable **WebSocket Protocol** (required for SignalR)
5. Set environment variables in IIS configuration

`web.config` is included automatically in the publish output.

---

## Interview Highlights

When presenting this project in an interview, emphasize:

1. **Clean Architecture** — Separation of Core, Infrastructure, and API layers
2. **Dual Data Access** — EF Core for CRUD + ADO.NET/SPs for analytics
3. **JWT + SignalR** — Same auth token works for REST API and WebSocket
4. **Middleware Pipeline** — Custom exception handling, logging, rate limiting
5. **Full-Stack Integration** — Angular consumes real APIs, not mock data
6. **Production Ready** — Health checks, security headers, Docker, IIS config
7. **Real-Time Features** — Live visitor counter and admin notifications

### Sample Interview Answer

> "I built DevPulse, a full-stack portfolio platform using ASP.NET Core 8 and Angular 18. The backend follows clean architecture with EF Core for CRUD and ADO.NET with stored procedures for analytics. I implemented JWT authentication, a custom middleware pipeline, and SignalR for real-time visitor tracking and contact notifications. The admin panel lets me manage all portfolio content through REST APIs, and the entire app can be deployed as a single package to IIS or Azure."

---

## License

This project is open source and available for portfolio and learning purposes.

---

## Contact

**Anshu** — [.NET Full Stack Developer](https://github.com/Java0657)

Built with ASP.NET Core 8 • Angular 18 • SQL Server • SignalR • JWT

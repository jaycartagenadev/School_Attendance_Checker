# 🏫 School Attendance Management System

An enterprise-grade, offline-first school attendance platform built with **Flutter**, **ASP.NET Core 10**, **PostgreSQL**, **Redis**, and **MinIO**.

---

## 📐 Architecture

```
mobile/ (Flutter)          backend/ (ASP.NET Core)
    │                           │
    │  REST API (JSON)           │
    └───────────────────────────►│
                                 │
                    ┌────────────▼────────────┐
                    │     Clean Architecture   │
                    ├─────────────────────────┤
                    │  API Layer (Controllers) │
                    │  Application (CQRS)      │
                    │  Domain (Entities/VOs)   │
                    │  Infrastructure (Redis,  │
                    │    MinIO, JWT, BCrypt)   │
                    │  Persistence (EF Core,   │
                    │    PostgreSQL repos)     │
                    └─────────────────────────┘
                         │         │        │
                    PostgreSQL   Redis    MinIO
```

---

## 🗂️ Repository Structure

```
school_attendance_checker/
├── mobile/                          # Flutter mobile app
│   ├── lib/
│   ├── test/
│   └── pubspec.yaml
├── backend/                         # ASP.NET Core 10 API
│   ├── src/
│   │   ├── SchoolAttendance.API/
│   │   ├── SchoolAttendance.Application/
│   │   ├── SchoolAttendance.Domain/
│   │   ├── SchoolAttendance.Infrastructure/
│   │   └── SchoolAttendance.Persistence/
│   └── tests/
│       ├── Application.Tests/
│       └── Integration.Tests/
├── docker/
│   ├── api/Dockerfile
│   └── postgres/init.sql
├── .github/workflows/
│   ├── backend-ci.yml
│   └── mobile-ci.yml
├── docker-compose.yml
├── .env.example
└── README.md
```

---

## 🚀 Quick Start

### Prerequisites
- Docker & Docker Compose
- .NET 10 SDK
- Flutter stable

### 1. Configure environment
```bash
cp .env.example .env
# Edit .env with your secrets
```

### 2. Start all services
```bash
docker-compose up -d
# With pgAdmin: docker-compose --profile dev up -d
```

### 3. Apply database migrations
```bash
cd backend
dotnet ef database update --project src/SchoolAttendance.Persistence --startup-project src/SchoolAttendance.API
```

### 4. Access services
| Service     | URL                            |
|-------------|--------------------------------|
| API         | http://localhost:8080          |
| API Docs    | http://localhost:8080/scalar/v1|
| Hangfire    | http://localhost:8080/hangfire |
| MinIO UI    | http://localhost:9001          |
| pgAdmin     | http://localhost:5050          |

---

## 🔐 Authentication Flow

```
POST /api/v1/auth/login → { accessToken, refreshToken }
POST /api/v1/auth/refresh-token → { accessToken, refreshToken } (rotated)
POST /api/v1/auth/logout → 204 No Content
```

---

## 🏗️ Phase Roadmap

| Phase | Status | Description |
|-------|--------|-------------|
| 1 | ✅ **Complete** | Solution setup, Docker, CI/CD |
| 2 | 🔄 Next | Backend Auth + Users |
| 3 | ⏳ Planned | Flutter Clean Architecture |
| 4–10 | ⏳ Planned | Features, Offline, Sync, Reports |

---

## 🔧 Key Environment Variables

See `.env.example` for all variables.

| Variable | Description |
|----------|-------------|
| `POSTGRES_PASSWORD` | Database password |
| `JWT_SECRET` | JWT signing secret (≥32 chars) |
| `REDIS_PASSWORD` | Redis auth password |
| `MINIO_SECRET_KEY` | MinIO secret key |

---

## 📦 Stack

**Backend:** ASP.NET Core 10, EF Core 9, PostgreSQL 16, Redis 7, MinIO, MediatR, FluentValidation, Serilog, BCrypt, Hangfire, Scalar

**Frontend:** Flutter, Riverpod, Dio, GoRouter, Isar, Freezed, flutter_secure_storage

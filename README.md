# Monvri

> Own your balance.

Monvri is a full-stack personal finance management
platform designed to help users track their income,
expenses, budgets, subscriptions, and savings goals.

## Project Status

Under active development.

## Tech Stack

- Frontend: React, TypeScript, Vite
- Backend: C#, ASP.NET Core 10 Web API
- ORM: Entity Framework Core
- Database: PostgreSQL 17
- Containerization: Docker Compose
- Testing: xUnit
- Version Control: Git

## Architecture

The backend follows Clean Architecture principles.

- Monvri.Domain
- Monvri.Application
- Monvri.Infrastructure
- Monvri.API
- Monvri.Tests

## Implemented

- Frontend and backend initialization
- Layered backend architecture
- PostgreSQL Docker configuration
- Entity Framework Core integration
- Development secrets management
- Database connectivity health endpoint
- Unit test infrastructure

## Planned Features

- User authentication and authorization
- Income and expense tracking
- Account and category management
- Monthly budget planning
- Subscription and bill tracking
- Savings goals
- Financial dashboard and analytics
- PDF and CSV export
- CI/CD pipeline

## Local Development

### Prerequisites

- Node.js 24
- .NET 10 SDK
- Docker and Docker Compose

### Database

From the project root:

```bash
cp .env.example .env
```

Set your own password in `.env`, then run:

```bash
docker compose up -d
```

### Backend

From the backend directory:

```bash
dotnet restore
dotnet tool restore
dotnet user-secrets init --project Monvri.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=127.0.0.1;Port=5433;Database=monvri_db;Username=monvri_user;Password=$(sed -n 's/^POSTGRES_PASSWORD=//p' ../.env)" --project Monvri.API
ASPNETCORE_ENVIRONMENT=Development dotnet run --project Monvri.API --no-launch-profile --urls http://localhost:5080
```

### Frontend

From the frontend directory:

```bash
npm ci
npm run dev
```

### Database Health Check

http://localhost:5080/health/db

## Security

Sensitive configuration is excluded from version
control. Database credentials are managed through
environment variables and .NET User Secrets during
local development.
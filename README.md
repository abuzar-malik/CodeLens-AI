# CodeLens-AI

Multi-language AI Code Review System that performs non-executing static analysis and generates developer-friendly explanations, fix suggestions, and improved code examples.

> **Phase 1 Scope:** Starting with the **Java** analysis module first, built on a modular analyzer abstraction so additional languages (Python, JavaScript, C/C++, TypeScript, Go, PHP, C#, Ruby, Kotlin) can be added incrementally.

> **Security & AI Notice:** Submitted code is never executed. Do not paste passwords, API keys, or proprietary company code. AI-generated explanations and fixes are suggestions only and should not be treated as a guarantee of correctness.

## Tech Stack

- **Frontend:** React + Vite + TypeScript + Tailwind CSS
- **Backend:** ASP.NET Core (.NET 9) + Entity Framework Core
- **Database:** Microsoft SQL Server (MSSQL)
- **Static Analysis:** Semgrep + Java-specific rules/configs (PMD / Checkstyle / built-in Java static inspection)
- **AI Layer:** OpenAI Responses API with Structured Outputs (fixed JSON schema + deterministic fallback when `OPENAI_API_KEY` is omitted)
- **Testing & CI/CD:** xUnit, Postman, GitHub Actions

## API Endpoints

- `GET /api/health` — Service health check and active analyzer languages
- `GET /api/languages` — List supported programming languages (Phase 1: Java active)
- `POST /api/reviews` — Submit code for static analysis and AI review
- `GET /api/reviews` — List saved reviews with pagination and search
- `GET /api/reviews/{id}` — Retrieve a saved review report
- `DELETE /api/reviews/{id}` — Delete a saved review

## Getting Started

### 1. Environment Configuration
Copy `.env.example` to `.env` (or configure `backend/src/CodeLensAI.Api/appsettings.Development.json` and environment variables):
- `ConnectionStrings__DefaultConnection`: MSSQL / LocalDB connection string
- `OPENAI_API_KEY`: OpenAI API key (optional for offline testing — falls back to rule-based explanations with a warning)
- `OPENAI_MODEL`: e.g. `gpt-4.1-mini`
- `SEMGREP_CLI_PATH`: Path to `semgrep` binary (optional — built-in Java static rules still run if absent)

### 2. Database Setup (Optional Manual Script)
The API automatically creates tables and seeds initial languages on startup when SQL Server is reachable, or you can run the scripts manually in order:
1. `database/scripts/01_create_database.sql`
2. `database/scripts/02_schema.sql`
3. `database/seeds/01_seed_languages.sql`

### 3. Run Backend & Tests
```bash
dotnet restore backend/CodeLensAI.sln
dotnet build backend/CodeLensAI.sln --no-restore
dotnet test backend/CodeLensAI.sln --no-build
dotnet run --project backend/src/CodeLensAI.Api/CodeLensAI.Api.csproj
```
Swagger UI is available at `http://localhost:5000/swagger` in Development mode.

### 4. Run Frontend
```bash
cd frontend
npm install
npm run dev
```
The frontend dev server runs on `http://localhost:5173` and proxies `/api` to `http://localhost:5000`.

## Folder Structure

```text
CodeLens-AI/
├── .github/
│   └── workflows/                    # GitHub Actions CI/CD workflows
├── analyzers/
│   ├── configs/java/                 # Java-specific static tool configs (PMD, Checkstyle)
│   └── semgrep/                      # Shared & Java Semgrep rules
├── backend/
│   ├── CodeLensAI.sln
│   ├── src/
│   │   ├── CodeLensAI.Api/           # ASP.NET Core controllers, DTOs, middleware
│   │   ├── CodeLensAI.Application/   # Orchestration, input validation, unified issue models
│   │   ├── CodeLensAI.Domain/        # Core entities and enums
│   │   ├── CodeLensAI.Infrastructure/# EF Core (MSSQL), OpenAI Responses API, CLI runner
│   │   └── CodeLensAI.Analyzers/     # Abstractions, Common parser, and Java module
│   └── tests/
│       ├── CodeLensAI.UnitTests/     # xUnit unit tests (analyzers, services, AI schemas)
│       └── CodeLensAI.IntegrationTests/ # xUnit API and persistence integration tests
├── database/
│   ├── scripts/                      # MSSQL setup/helper scripts
│   └── seeds/                        # Initial seed data (Java language metadata)
├── docs/                             # Architecture, API spec, and adding-a-language guide
├── frontend/                         # React + TypeScript + Tailwind CSS UI
└── postman/                          # Postman collections and environment files
```

# School Portal — ADO.NET Full-Stack Implementation (Application 01)

A role-based student marks portal. Teachers manage marks (create, read, update, delete); Students have read-only access.

## Tech stack

| Layer | Technology |
|---|---|
| Frontend | Angular 20 (TypeScript), standalone components, HttpClient + JWT interceptor |
| Backend | ASP.NET Core Web API (.NET 9), controllers |
| Data access | ADO.NET (`Microsoft.Data.SqlClient`): `SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlDataAdapter` + `DataTable` — no ORM |
| Database | SQL Server (SchoolDb), managed with SSMS |
| Security | JWT bearer authentication, role-based authorization, BCrypt password hashing |
| Backend tests | xUnit + Moq |
| Frontend tests | Jasmine + Karma, `HttpTestingController` |
| Hosting (local) | IIS Express via Visual Studio 2022 |
| Source control | Git + GitHub |

## Folder structure

```
SchoolPortal-ADO/
├── database/
│   └── SchoolDb.sql              Schema: Users, Subjects, Marks + seed subjects
├── backend/
│   ├── SchoolPortal.Api/
│   │   ├── Controllers/          AuthController, MarksController, LookupsController
│   │   ├── Services/             AuthService, MarkService (business rules)
│   │   ├── Repositories/         ADO.NET data access layer (DAL)
│   │   ├── Models/               Entities and DTOs
│   │   └── Program.cs            DI, JWT, CORS, Swagger, middleware pipeline
│   └── SchoolPortal.Tests/       xUnit + Moq unit tests
└── frontend/
    └── src/app/
        ├── services/             AuthService, MarksService
        ├── interceptors/         authInterceptor (adds Bearer token, handles 401)
        ├── guards/               authGuard (protects /marks)
        └── pages/                login, register, marks
```

## Architecture

```
Angular (HTTP + JWT)  →  Controller  →  Service  →  Repository (ADO.NET)  →  SQL Server
```

- **Controller** — receives HTTP requests, enforces `[Authorize]` / roles, maps results to status codes.
- **Service** — business rules and validation (e.g. score must be 0–100).
- **Repository** — raw, parameterized SQL using ADO.NET; manual mapping from rows to objects.
- Every layer depends on an **interface** and is registered with **dependency injection**, so tests can replace any layer with a mock.

## Database design

| Table | Purpose |
|---|---|
| `Users` | Teachers and Students (`Designation` CHECK constraint), unique `Email`, BCrypt `PasswordHash` |
| `Subjects` | Subject master list (normalized — subject names stored once) |
| `Marks` | Score per student per subject; FKs to Users and Subjects; `UNIQUE (StudentId, SubjectId)`; `EnteredBy` audit column; `CHECK (Score BETWEEN 0 AND 100)` |

## Roles

| Action | Student | Teacher |
|---|---|---|
| Register / log in | Yes | Yes |
| View marks | Yes | Yes |
| Add / edit / delete marks | No (API returns 403, buttons not rendered) | Yes |

## API endpoints

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public — returns JWT |
| GET | `/api/marks` | Any logged-in user |
| GET | `/api/marks/{id}` | Any logged-in user |
| POST | `/api/marks` | Teacher |
| PUT | `/api/marks/{id}` | Teacher |
| DELETE | `/api/marks/{id}` | Teacher |
| GET | `/api/lookups/subjects` | Any logged-in user |
| GET | `/api/lookups/students` | Teacher |

Status codes used: 200, 201, 204, 400, 401, 403, 404, 409.

## Running locally

### 1. Database
Open `database/SchoolDb.sql` in SSMS and execute it.

### 2. Backend
1. Open `backend/SchoolPortal.sln` in Visual Studio 2022 (17.12+).
2. In `SchoolPortal.Api/appsettings.json`, set `ConnectionStrings:Default` to your SQL Server instance.
3. Select the **IIS Express** profile and press **F5**.
4. Swagger UI: `https://localhost:44320/swagger`

### 3. Frontend
```
cd frontend
npm install
npm start
```
Open `http://localhost:4200`.

## Running the tests

| Suite | Command | Result |
|---|---|---|
| Backend (xUnit + Moq) | Visual Studio → Test Explorer → Run All, or `dotnet test` in `backend/` | 23 passing |
| Frontend (Jasmine + Karma) | `npx ng test --watch=false` in `frontend/` | 14 passing |

Backend tests mock the repository/service layers, so they run without SQL Server.

## Package version notes

.NET 9 is the target framework. Some of the newest package releases no longer include a .NET 9 build, so these are pinned:

| Package | Version | Reason |
|---|---|---|
| Microsoft.Data.SqlClient | 6.0.2 | Newer versions fall back to a placeholder build that throws `PlatformNotSupportedException` on .NET 9 |
| Swashbuckle.AspNetCore | 9.0.6 | Last major version targeting net8.0/net9.0 |
| Microsoft.AspNetCore.Authentication.JwtBearer | 9.0.x | Must match the ASP.NET Core framework version |
| Angular | 20 | Last version using Karma + Jasmine as the default test runner |

## Security notes

- Passwords are hashed with BCrypt (salted, one-way); plain passwords are never stored.
- All SQL uses parameters (`@param`) to prevent SQL injection.
- JWTs are validated for issuer, audience, lifetime and signing key; tokens expire after 60 minutes.
- Role checks are enforced on the API; hiding buttons in the UI is for usability only.
- The JWT signing key is in `appsettings.json` for local development only; in production it belongs in environment variables or a secrets store.

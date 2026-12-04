# School Portal — ADO.NET Full-Stack Implementation (Application 01)

A role-based student marks portal. Teachers manage marks (create, read, update, delete), Students have read-only access, and an Admin approves teacher accounts.

## Tech stack

| Layer | Technology |
|---|---|
| Frontend | Angular 20 (TypeScript), standalone components, HttpClient with an auth interceptor |
| Backend | ASP.NET Core Web API (.NET 9), controllers |
| Data access | ADO.NET (`Microsoft.Data.SqlClient`): `SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlDataAdapter` + `DataTable` — no ORM |
| Database | SQL Server (SchoolDb), managed with SSMS, versioned with numbered change scripts |
| Security | JWT in HttpOnly cookies, rotating refresh tokens, role-based authorization, BCrypt password hashing, User Secrets |
| Backend tests | xUnit + Moq |
| Frontend tests | Jasmine + Karma, `HttpTestingController` |
| Hosting (local) | IIS Express via Visual Studio 2022; Angular dev server with an API proxy |
| Source control | Git + GitHub |

## Folder structure

```
SchoolPortal-ADO/
├── database/
│   ├── SchoolDb.sql              v1: create database, Users, Subjects, Marks, seed subjects
│   ├── 002_AdminApproval.sql     v2: Admin role, Status / ReviewedBy / ReviewedAt
│   └── 003_RefreshTokens.sql     v3: RefreshTokens table
├── backend/
│   ├── SchoolPortal.Api/
│   │   ├── Controllers/          Auth, Marks, Lookups, Admin
│   │   ├── Services/             AuthService, MarkService (business rules)
│   │   ├── Repositories/         ADO.NET data access layer (DAL)
│   │   ├── Models/               Entities and DTOs
│   │   └── Program.cs            DI, JWT (cookie), Swagger, middleware, admin seeding
│   └── SchoolPortal.Tests/       xUnit + Moq unit tests
└── frontend/
    ├── proxy.conf.json           Forwards /api to the API (same-origin cookies)
    └── src/app/
        ├── services/             AuthService, MarksService, AdminService
        ├── interceptors/         authInterceptor (silent refresh + retry on 401)
        ├── guards/               authGuard, adminGuard
        └── pages/                login, register, marks, admin
```

## Architecture

```
Browser ──► Angular dev server (:4200) ──/api proxy──► Controller ──► Service ──► Repository (ADO.NET) ──► SQL Server
```

- **Controller** — HTTP endpoints, `[Authorize]` / role checks, status codes, cookies.
- **Service** — business rules and validation (score range, registration rules, token rotation).
- **Repository** — raw, parameterized SQL using ADO.NET; manual mapping from rows to objects.
- Every layer depends on an **interface** registered with **dependency injection**, so tests can replace any layer with a mock.

## Database design

| Table | Purpose |
|---|---|
| `Users` | Admin / Teacher / Student (`Designation` CHECK), unique `Email`, BCrypt `PasswordHash`, `Status` (Pending / Approved / Rejected), audit columns `ReviewedBy`, `ReviewedAt` |
| `Subjects` | Subject master list (normalized — names stored once) |
| `Marks` | Score per student per subject; FKs to Users and Subjects; `UNIQUE (StudentId, SubjectId)`; `CHECK (Score BETWEEN 0 AND 100)`; `EnteredBy` audit column |
| `RefreshTokens` | SHA-256 hash of each refresh token, expiry, revocation time and the hash of the token that replaced it |

## Roles

| Action | Student | Teacher | Admin |
|---|---|---|---|
| Register | Yes (approved immediately) | Yes (Pending until approved) | No — created once at startup from User Secrets |
| Log in | Yes | After admin approval | Yes |
| View marks | Yes | Yes | Yes |
| Add / edit / delete marks | No (403) | Yes | No (403) |
| Approve / reject teachers | No | No | Yes |

## Authentication design

- **Access token:** JWT, 15 minutes, sent in an `access_token` cookie (`HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/api`).
- **Refresh token:** 64 random bytes, 7 days, sent in a `refresh_token` cookie restricted to `Path=/api/auth`. Only its SHA-256 hash is stored.
- **Rotation:** every refresh issues a new refresh token and revokes the old one (`ReplacedByHash` records the chain).
- **Reuse detection:** presenting an already-revoked refresh token revokes every session for that user.
- **Status re-check:** a refresh fails if the user is no longer approved.
- **Silent refresh:** the Angular interceptor catches a 401, calls `/api/auth/refresh` once (shared by concurrent requests), and retries the original request.
- **No tokens in JavaScript:** the frontend keeps only the user's name and role in memory and restores them from `/api/auth/me` on page load.
- **Same origin:** the Angular dev proxy serves the API under the frontend's origin, so `SameSite=Strict` cookies work and CORS is not enabled.

## API endpoints

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register` | Public (Teacher or Student only) |
| POST | `/api/auth/login` | Public — sets cookies, returns user info |
| POST | `/api/auth/refresh` | Refresh cookie — rotates tokens |
| POST | `/api/auth/logout` | Revokes refresh token, clears cookies |
| GET | `/api/auth/me` | Any logged-in user |
| GET | `/api/marks` | Any logged-in user |
| GET | `/api/marks/{id}` | Any logged-in user |
| POST | `/api/marks` | Teacher |
| PUT | `/api/marks/{id}` | Teacher |
| DELETE | `/api/marks/{id}` | Teacher |
| GET | `/api/lookups/subjects` | Any logged-in user |
| GET | `/api/lookups/students` | Teacher |
| GET | `/api/admin/pending-teachers` | Admin |
| PUT | `/api/admin/teachers/{id}/approve` | Admin |
| PUT | `/api/admin/teachers/{id}/reject` | Admin |

Status codes used: 200, 201, 204, 400, 401, 403, 404, 409.

## Running locally

### 1. Database
Run the scripts in `database/` **in order** in SSMS: `SchoolDb.sql`, then `002_AdminApproval.sql`, then `003_RefreshTokens.sql`.

### 2. Secrets (never committed)
From the repository root:

```powershell
dotnet user-secrets init --project backend\SchoolPortal.Api

$b = New-Object byte[] 64; [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($b)) --project backend\SchoolPortal.Api; $b = $null

dotnet user-secrets set "ConnectionStrings:Default" "Server=<your-server>;Database=SchoolDb;Trusted_Connection=True;TrustServerCertificate=True;" --project backend\SchoolPortal.Api

dotnet user-secrets set "Admin:Email" "admin@school.com" --project backend\SchoolPortal.Api
$p = Read-Host "Admin password (min 12 chars)" -AsSecureString
$plain = [Net.NetworkCredential]::new('', $p).Password
dotnet user-secrets set "Admin:Password" $plain --project backend\SchoolPortal.Api
$p = $null; $plain = $null
```

The admin account is created on first start. `Admin:Password` can then be removed from secrets.

In production, use environment variables (`Jwt__Key`, `ConnectionStrings__Default`) or a vault such as Azure Key Vault.

### 3. Backend
1. Open `backend/SchoolPortal.sln` in Visual Studio 2022 (17.12+).
2. Select the **IIS Express** profile and press **F5**.
3. Swagger UI: `https://localhost:44320/swagger`

### 4. Frontend
```
cd frontend
npm install
npm start
```
Open `http://localhost:4200`. `npm start` runs `ng serve` with `proxy.conf.json`.

## Running the tests

| Suite | Command | Result |
|---|---|---|
| Backend (xUnit + Moq) | Visual Studio → Test Explorer → Run All, or `dotnet test` in `backend/` | 43 passing |
| Frontend (Jasmine + Karma) | `npx ng test --watch=false` in `frontend/` | 18 passing |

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

- Passwords are hashed with BCrypt (salted, slow, one-way); refresh tokens with SHA-256 (they are long and random).
- All SQL uses parameters (`@param`) to prevent SQL injection.
- Tokens live only in HttpOnly cookies, so scripts cannot read them; `SameSite=Strict` blocks cross-site request forgery.
- JWTs are validated for issuer, audience, lifetime (30-second clock skew) and signing key.
- Role checks are enforced on the API; hiding buttons in the UI is for usability only.
- The JWT signing key and connection string are stored in User Secrets, outside the repository. The key was rotated after an earlier version was committed, so the old value is worthless.
- Known limitation: an XSS bug could still send requests while the page is open (cookies are attached automatically), but it cannot steal the tokens for later use.

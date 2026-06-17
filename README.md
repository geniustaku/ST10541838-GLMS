# Global Logistics Management System (GLMS)

Part 3 submission for EAPD7111 Enterprise Application Development. The application built in Part 2 has been decoupled into a service-oriented architecture, containerised with Docker, and covered by an automated integration test suite.

| | |
|---|---|
| Student | Genius Mhirizhonga |
| Student number | ST10541838 |
| Module | EAPD7111 |
| Institution | IIE Rosebank College |

## Solution layout

```
GLMS.sln
├── GLMS.Api/          ASP.NET Core Web API. Owns the database and business rules.
├── GLMS.Web/          ASP.NET Core MVC. Talks to the API over HTTP only.
├── GLMS.Tests/        Unit tests (17) and integration tests (12).
├── docker-compose.yml Orchestrates SQL Server, the API and the MVC web app.
├── GLMS.Api/Dockerfile  Multi-stage build for the API image.
└── GLMS.Web/Dockerfile  Multi-stage build for the web image.
```

The API exposes its OpenAPI document at `/swagger` and protects every endpoint with JWT bearer authentication. The MVC client requests a token from `POST /api/auth/login`, stores it in an authentication cookie, and attaches it as a Bearer header on every outgoing request.

## Run locally with Docker

Make sure Docker Desktop is running, then from the repository root:

```bash
git clone https://github.com/geniustaku/ST10541838-GLMS.git
cd ST10541838-GLMS
docker compose up --build
```

When all three containers are healthy:

- Web app:    http://localhost:8080
- API + Swagger: http://localhost:5001/swagger
- Login:      `admin` / `Admin123`

The first run takes a couple of minutes because Docker builds the .NET images and pulls the Azure SQL Edge image. Subsequent runs reuse the cached layers.

To shut everything down:

```bash
docker compose down
```

## Run the automated tests

```bash
dotnet test
```

This executes 29 tests:

- 17 unit tests covering the strategy, observer and repository patterns plus the workflow rule.
- 12 integration tests built on `WebApplicationFactory<Program>` and an in-memory EF Core provider. They exercise the live API surface, including a Create-then-Read flow that verifies data integrity end to end.

## Architecture in one paragraph

The presentation layer (`GLMS.Web`) has no database dependency at all. It uses a typed `HttpClient` to call the service layer (`GLMS.Api`), which is the only project that knows about Entity Framework Core, the repositories, the service classes that hold the business rules, and the three Gang-of-Four patterns from Part 2: Repository, Strategy and Observer. Containerisation places the SQL database, the API and the MVC client in three Docker services that share a private bridge network and reach each other by service name.

## Backup live URL (Part 2 monolith)

The Part 2 monolithic web application remains hosted at:

```
https://glms-st10541838.azurewebsites.net
```

It is kept online as a reference for the previous submission and is not part of the Part 3 grading.

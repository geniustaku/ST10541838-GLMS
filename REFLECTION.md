# Technical Reflection Report

EAPD7111 Part 3 — Genius Mhirizhonga — ST10541838 — IIE Rosebank College

---

## 1. DevOps and CI/CD

Automated testing is the safety net that keeps a continuous delivery pipeline honest. In a CI/CD pipeline the same change that the developer pushes to a branch is the change that is built, tested, packaged and deployed. If the tests are missing, weak, or run only on the developer's laptop, the pipeline will happily deliver bugs to production. The discipline only works if the pipeline can answer one question for every commit: do the things this codebase promised to do still work?

For this submission the integration tests live in `GLMS.Tests/IntegrationTests/`. They are written against `WebApplicationFactory<Program>` so they boot the actual API with the actual middleware (authentication, model binding, routing, validation) and only swap out the database for the EF Core in-memory provider. That mix is deliberate. We want to catch failures in our own code rather than failures in SQL Server. So the tests prove that:

- Unauthenticated requests are rejected with HTTP 401.
- A valid login returns HTTP 200 with a JWT.
- `GET /api/contracts` returns HTTP 200 and a JSON array.
- A bad payload to `POST /api/contracts` returns HTTP 400.
- A `POST /api/contracts` followed by `GET /api/contracts/{newId}` returns the same data we sent in — proof that creation persisted and that the API serialised both ends consistently.
- A `PATCH /api/contracts/{id}/status` flips the status and the next read confirms the change. This single test catches a class of bugs where the controller forgets to call `SaveChanges`, the repository forgets to attach the observer subject, or the JSON property name no longer matches the model.

In a real pipeline these tests run on every push. If a developer accidentally renames `serviceLevel` to `level`, three integration tests fail instantly. The change does not merge. The bug never reaches production. This is the value of automation: each guard rail catches an entire category of mistake on the way in.

## 2. Containerisation and the "works on my machine" problem

A developer's laptop is full of accidental details — a Java version, a Node version, the local time zone, the installed SQL Server, an environment variable picked up from a `.bashrc`. Software that works on that laptop is implicitly relying on every one of those details. The moment the same code runs on a colleague's laptop, on the build server, or on the production host, anything that was implicit can shift, and the program breaks.

Docker solves this by packaging the runtime, dependencies, environment variables and entrypoint together. The image we ship is the binary plus everything it needs to run. The host machine just provides the kernel.

This project demonstrates the idea concretely:

- The `GLMS.Api/Dockerfile` is multi-stage. The first stage uses the .NET 9 SDK image to restore and publish the project. The second stage uses the slimmer ASP.NET runtime image and copies only the published output. The resulting image has no SDK, no source code and no `obj/` rubbish — just the running application.
- The `GLMS.Web/Dockerfile` mirrors the same pattern for the MVC client.
- `docker-compose.yml` brings up three containers — `sql-server-db`, `glms-backend-api`, `glms-frontend-web` — on a private bridge network. Each container reaches the others using the service name as a DNS hostname, so the API's connection string is literally `Server=sql-server-db,1433;...` and the web client's API base URL is literally `http://glms-backend-api:8080`. There is no environment-specific IP or hostname anywhere.
- Configuration is passed via Docker Compose environment variables (the JWT secret, the SQL password, the admin credentials, the API URL). Nothing is baked into the image.

The result is one command — `docker compose up --build` — that brings the entire system to life on any machine with Docker installed. The same command works on macOS, Windows and Linux. The same command will work on a colleague's laptop next week or on a build agent next year, because every detail that used to be implicit is now declared inside the repository.

## 3. Reflection on the project journey

Part 1 was about choosing a framework (TOGAF), defining the three patterns and writing the proposal. Part 2 was a working monolith. Part 3 changed the shape of the system without changing what it does, and that was the hardest part to internalise. Most of my time was not spent writing new features. It was spent **moving code**: the DbContext from `GLMS.Web/Data` into `GLMS.Api/Data`, the repositories, the services, the observers, the migrations. Every namespace had to change. The unit tests from Part 2 had to keep passing without modification — proof that the patterns we built were sound enough to move without rotting.

The hardest practical problem was the JWT round trip. The MVC client logs the operator in once, and that login has to carry through to every API call. The clean solution turned out to be: store the JWT as a claim inside the MVC's authentication cookie, then read it back inside a typed `HttpClient` wrapper that adds it as a `Bearer` header on every outgoing request. The view layer did not change at all. That feeling — touching only the boundary between the two projects and leaving the rest alone — is the practical meaning of separation of concerns.

The integration tests gave me the most confidence. The single Create-then-Read test caught two of my mistakes during development: one when the controller returned the wrong status code, and one when the JSON property name on the Contract didn't match what the test expected. Each time the test pointed at exactly the right line. That is the lesson I take into future work: write the integration test before the system is in production, not after, because the test is also documentation of what "correct" means.

Looking back across the three parts I have a clearer picture of how cloud-native applications come together. A web client is not the application; it is a window onto a service that lives somewhere else. The service is not the database; it owns the database. The database is not the platform; it is one container in a larger orchestration. Each layer has a single responsibility and communicates with the next via a contract that does not leak implementation details. That principle scales from a three-container Compose file on a laptop to a Kubernetes cluster running production workloads, and the discipline is the same in both cases.

---

End of report.

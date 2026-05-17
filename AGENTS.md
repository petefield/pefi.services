# AGENTS.md

## Purpose

This repository is a small .NET 10 service manager for Docker Compose projects.

- `src/Pefi.Services` is the ASP.NET Core backend.
- `src/Pefi.Portal` is the Blazor WebAssembly frontend.
- The backend serves the frontend and exposes the API used by the portal.

## Solution Shape

There is no single root solution file.

- `src/Pefi.Services/Pefi.Services.csproj`
  - Main executable entry point.
  - Minimal API app.
  - References `Pefi.Portal` and serves its static assets.
- `src/Pefi.Portal/Pefi.Portal.csproj`
  - Blazor WebAssembly client.
  - UI for browsing, creating, editing, starting, stopping, and deleting compose projects.

Use the services project as the primary build and run target unless you are intentionally working only on the portal.

## Runtime Model

The backend in `src/Pefi.Services/Program.cs` does four main things:

1. Registers OpenAPI and Swagger in development.
2. Connects to Docker through `/var/run/docker.sock`.
3. Serves the Blazor app under `/portal`.
4. Maps endpoint classes from `src/Pefi.Services/Endpoints`.

Project compose files are persisted under:

- `~/.pefi/projects/<project>/docker-compose.yml`

This path is created by `ProjectStorageService`.

## API Conventions

Endpoints are implemented as small classes under `src/Pefi.Services/Endpoints` that implement `IEndpoint`.

Current route patterns include:

- `GET /projects`
- `POST /projects?project=<name>`
- `GET /projects/{project}`
- `PUT /projects/{project}`
- `DELETE /projects/{project}`
- `POST /projects/{project}/start`
- `POST /projects/{project}/stop`
- `POST /projects/{project}/restart`
- `GET /containers`

When adding backend behavior, prefer matching the existing endpoint-per-file pattern instead of introducing controller layers.

## Frontend Conventions

The portal is a straightforward Blazor WASM app.

- Routing lives in `.razor` pages under `src/Pefi.Portal/Pages`.
- `Services.razor` lists compose projects.
- `ServiceNew.razor` creates projects.
- `ServiceDetail.razor` edits and redeploys projects.
- `Shared/ComposeEditor.razor` contains the compose-builder UI and YAML generation logic.

The frontend currently calls backend routes with relative URLs such as `projects` and expects the backend and portal to share the same origin.

## Docker-Specific Notes

This app is designed to manage local Docker Compose workloads.

- The containerized runtime mounts `/var/run/docker.sock`.
- `DockerCommandService` shells out to the Docker CLI.
- The repository `Dockerfile` installs `docker-ce-cli` and the compose plugin.
- `docker-compose.yml` maps port `8080:8080` and persists `~/.pefi` data in a named volume.

Avoid changes that assume Docker is remote or unavailable unless that is the explicit task.

## Validation

Primary validation command:

```bash
dotnet build src/Pefi.Services/Pefi.Services.csproj
```

Useful local run command:

```bash
dotnet run --project src/Pefi.Services/Pefi.Services.csproj
```

Development launch profile currently binds to `http://localhost:5264`.

There is no dedicated test project in the repository at the moment, so build verification is the default minimum check after code changes.

## Change Guidance For Agents

- Prefer small changes that preserve the existing minimal API style.
- Keep new backend endpoints in `src/Pefi.Services/Endpoints`.
- Keep Docker/storage logic in `src/Pefi.Services/Services` unless there is a clear need to refactor.
- Preserve the portal route prefix `/portal`.
- Be careful when changing YAML generation/parsing in `ComposeEditor.razor` and `ServiceDetail.razor`; those two areas are tightly coupled.
- Do not silently change persistence location semantics under `~/.pefi/projects`.
- Ignore `bin/` and `obj/` outputs when reasoning about the source tree.

## Entry Files

- Backend startup: `src/Pefi.Services/Program.cs`
- Backend services: `src/Pefi.Services/Services/*.cs`
- Backend endpoints: `src/Pefi.Services/Endpoints/*.cs`
- Frontend startup: `src/Pefi.Portal/Program.cs`
- Frontend router: `src/Pefi.Portal/App.razor`
- Frontend shared editor: `src/Pefi.Portal/Shared/ComposeEditor.razor`

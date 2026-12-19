# Implementation Plan: Hot Reloading for Local Development

**Branch**: `sdd-hmr` | **Date**: 2026-12-18 | **Spec**: [spec.md](./spec.md)

## Summary

Add an opt-in entry file, `docker-compose.dev.yml`, which includes `docker-compose.yml` merged with
`docker-compose.dev.overrides.yml`. The overrides file changes only the `api` and `frontend` services.
The API runs from the existing `build` stage of its Dockerfile. The frontend runs from a `deps` stage split
out of its existing `build` stage, so it can start without a production build. Source is bind-mounted
read-only. The frontend runs the Vite dev server and the API
runs `dotnet watch`. Standard mode behaves the same, and no application code changes.

## Technical Context

**Language/Version**: C# on .NET 10; TypeScript 7 on Node LTS

**Primary Dependencies**: Existing only: Vite 8, `@vitejs/plugin-react`, and `dotnet watch` from the
.NET SDK image. No new dependencies.

**Storage**: Existing PostgreSQL 16 service and `db-data` volume, shared by both modes

**Testing**: Observation in the running stack, following [quickstart.md](./quickstart.md). Existing
NUnit tests are unaffected.

**Target Platform**: Docker on Linux, or WSL2 with the source on the Linux filesystem.
Other filesystems may need `DEV_USE_POLLING=true`.
The compose structure is confirmed on the installed Docker Compose v2.38.1.

**Project Type**: Web application (frontend, API, database)

**Performance Goals**: Frontend edits visible within 2 seconds; API edits effective within 10 seconds

**Constraints**: No change to standard mode; no database host port; no internal details
in API errors; no build output written to the source tree

**Scale/Scope**: Two new compose files, a stage split in `frontend/Dockerfile`, and a README section

## Constitution Check

*GATE: Passed before research and re-checked after design.*

| Principle | Result | How the design complies |
|-----------|--------|-------------------------|
| I. One-Command Startup | Pass | `docker-compose.yml` and `.env.example` do not change. |
| II. Isolated Development Tooling | Pass | All dev configuration is in two separate files, neither of which Compose loads automatically. The `deps` stage has no dev settings, and the production build runs the same steps. Separate image names keep dev images from replacing production ones. |
| III. Private Database | Pass | The dev files do not override `db`, so no port is published. |
| IV. No Committed Secrets | Pass | The dev files contain no credentials. |
| V. Opaque API Errors | Pass, verify | The API stays in the `Production` environment, so the developer exception page is off. The fix for type names in 400 responses is already on `main`. The quickstart checks actual 400 and 500 responses. |
| VI. Observed Behavior Defines Done | Pending | Requires the quickstart to be run in the stack during implementation. |
| VII. Smallest Working Change | Pass | Reuses the existing Dockerfiles, with one stage split. No new Dockerfile, package, or code change. |

## Design

### Compose files

`docker-compose.dev.yml` contains only the include:

```yaml
include:
  - path:
      - docker-compose.yml
      - docker-compose.dev.overrides.yml
```

The settings below go in `docker-compose.dev.overrides.yml`. That file is not meant to be run directly.

### API overrides

| Setting | Value | Reason |
|---------|-------|--------|
| `image` | `task-manager-api-dev` | Avoids overwriting the production image tag. |
| `build.target` | `build` | This stage has the SDK and restored packages. |
| `command` | `dotnet watch --non-interactive run --no-launch-profile` | Restarts without prompting when an edit cannot be hot reloaded. Skips `launchSettings.json`, which would select the `Development` environment. |
| `environment` | `ASPNETCORE_ENVIRONMENT=Production`, `ASPNETCORE_HTTP_PORTS=8000`, `ArtifactsPath=/tmp/artifacts` | Uses the real database and opaque errors, matches the production port, and keeps build output out of the source mount. |
| `volumes` | `./api/src:/src:ro` | Makes edits visible without letting the container write to the source. |
| `healthcheck.start_period` | `2m` | Allows for the first compile. The inherited 3 seconds could delay the next check by 90 seconds and hold up the frontend. |

`ASPNETCORE_ENVIRONMENT` must not be `Development`: `appsettings.Development.json` replaces the
database with an in-memory repository, which would lose tasks on restart and break FR-007.

### Frontend overrides

| Setting | Value | Reason |
|---------|-------|--------|
| `image` | `task-manager-frontend-dev` | Avoids overwriting the production image tag. |
| `build.target` | `deps` | This stage has Node, installed packages, the source, and `VITE_API_BASE_URL`, but does not run the production build. |
| `command` | `npm run dev -- --host 0.0.0.0 --port 3000 --strictPort` | Matches the production address and the API's allowed CORS origin. |
| `volumes` | `./frontend/src:/app/src:ro`, `./frontend/public:/app/public:ro` | Covers application source while leaving the image's `node_modules` in place. |

### Optional polling

The overrides file passes one optional variable, `DEV_USE_POLLING`, to both services:

| Service | Environment setting |
|---------|---------------------|
| `api` | `DOTNET_USE_POLLING_FILE_WATCHER: ${DEV_USE_POLLING:-false}` |
| `frontend` | `CHOKIDAR_USEPOLLING: ${DEV_USE_POLLING:-false}` |

Developers who need it add `DEV_USE_POLLING=true` to `.env`. It is off by default and is not added to
`.env.example`, because the standard setup does not need it. The README says it may be necessary on
Windows, particularly when the repository is on a Windows drive instead of the WSL filesystem.

### Accepted limits

- Changes to dependencies, `index.html`, or tool configuration require restarting the dev command
  with `--build`.
- Changes to files in `frontend/public/` may need a manual browser refresh.
- The API's `build` stage also publishes the API, so API code that does not compile when dev mode is
  *started* stops startup. Errors introduced while it is running are recoverable. Frontend type errors do
  not stop startup.

## Project Structure

### Documentation (this feature)

```text
specs/001-dev-hot-reload/
├── plan.md
├── research.md
├── quickstart.md
├── contracts/
│   └── dev-mode.md
└── tasks.md             # Created by /speckit-tasks
```

There is no `data-model.md` because the feature adds or changes no data.

### Source Code (repository root)

```text
docker-compose.dev.yml            # New; entry file that includes the next two
docker-compose.dev.overrides.yml  # New; api and frontend overrides
docker-compose.yml                # Unchanged
README.md                         # Add development mode instructions
api/Dockerfile                    # Unchanged; build stage reused
api/src/                          # Unchanged; mounted in dev mode
frontend/Dockerfile               # Split build stage into deps and build
frontend/src/                     # Unchanged; mounted in dev mode
frontend/public/                  # Unchanged; mounted in dev mode
```

**Structure Decision**: Keep the existing `api/`, `frontend/`, and `db/` layout and put the dev files
beside the production compose file. Both modes then use the same `.env`, project name, and database volume.

## Complexity Tracking

No constitution violations to justify.

# Contract: Development Mode

All commands run from the repository root, after `.env` is copied from `.env.example`.

## Commands

| Purpose | Command |
|---------|---------|
| Start development mode | `docker compose -f docker-compose.dev.yml up --build` |
| Apply dependency or configuration changes | Stop, then run the start command again |
| Stop development mode | `docker compose -f docker-compose.dev.yml down` |
| Start standard mode | `docker compose up --build` (unchanged) |

Stop one mode before starting the other. Neither `down` command deletes task data unless `-v` is added.

## Guarantees

| Interface | Standard mode | Development mode |
|-----------|---------------|------------------|
| App | `http://localhost:3000` | Same |
| API | `http://localhost:8000` | Same |
| Database from host | Not reachable | Not reachable |
| Task data | `db-data` volume | Same volume |
| API error responses | No internal details | Same |
| Source edits while running | No effect | Applied automatically |

## Optional setting

| Variable | Default | Purpose |
|----------|---------|---------|
| `DEV_USE_POLLING` | `false` | Set to `true` in `.env` if saved changes are not detected. This may be necessary on Windows. Has no effect on standard mode. |

Restart development mode after changing it.

## What reloads automatically

| Change | Result |
|--------|--------|
| `frontend/src/` | Updated in the open tab |
| `frontend/public/` | Served without a rebuild; may need a manual browser refresh |
| `api/src/` C# source | Hot reloaded, or the API restarts itself |
| Dependencies, `frontend/index.html`, tool configuration, Dockerfiles | Requires the start command with `--build` |
| `db/` scripts | Not applied to an existing database |

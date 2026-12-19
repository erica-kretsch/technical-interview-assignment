# Quickstart Validation: Hot Reloading

Commands and guarantees are defined in [contracts/dev-mode.md](./contracts/dev-mode.md). Revert each test
edit when its check is complete.

## Prerequisites

- Docker is running.
- The repository is on a Linux filesystem, and ports 3000 and 8000 are free.
- `.env` has been copied from `.env.example`.

## 1. Configuration

```bash
docker compose -f docker-compose.dev.yml config --quiet
docker compose -f docker-compose.dev.yml config --format json | jq '.services.db.ports'
git diff main --stat -- docker-compose.yml .env.example api/Dockerfile frontend/Dockerfile
```

**Expect**: the first command succeeds, the second prints `null`, and the third prints nothing.

## 2. Development startup

```bash
docker compose -f docker-compose.dev.yml up --build
```

**Expect**: the app loads at `http://localhost:3000`, `http://localhost:8000/health` reports healthy, and
the API log says `Hosting environment: Production`. Create a task for the checks below.

## 3. Frontend edits (FR-003, FR-004, FR-006, SC-001)

1. Change visible text in `frontend/src/App.tsx`. **Expect**: the open tab updates without a refresh.
2. Type in the new task form, then change a style in `frontend/src/App.css`. **Expect**: the style
   changes and the typed text remains.
3. Save a syntax error, then fix it. **Expect**: the error is shown, then the app recovers.
4. Make 10 edits. **Expect**: all appear, at least 9 within 2 seconds.

## 4. API edits (FR-005, FR-006, FR-007, SC-002, SC-005)

1. Change the title message in `api/src/Program.cs`, then send an invalid title:

   ```bash
   curl -s -X POST http://localhost:8000/tasks -H 'Content-Type: application/json' -d '{"title":5}'
   ```

   **Expect**: the new message.
2. Add a temporary route to `Program.cs`. **Expect**: the API restarts itself and serves the route.
3. Save a compile error, then fix it. **Expect**: the error is in the API log, then the API recovers.
4. Make 10 edits. **Expect**: all take effect, at least 9 within 10 seconds, and the task is still there.

## 5. Errors and isolation (FR-009, FR-010)

```bash
docker compose -f docker-compose.dev.yml stop db
curl -i http://localhost:8000/tasks
docker compose -f docker-compose.dev.yml start db
docker compose -f docker-compose.dev.yml ps db
git status --short
```

**Expect**: a 500 response with no exception, stack trace, or connection details; full details in the API
log; no host port listed for `db`; and no build output in the working tree.

## 6. Polling

```bash
for value in false true; do
  DEV_USE_POLLING=$value docker compose -f docker-compose.dev.yml config | grep POLL
done
```

**Expect**: both watcher settings are `false`, then both are `true`. Start development mode with
`DEV_USE_POLLING=true` and repeat one frontend and one API edit. **Expect**: both still reload.

If a Windows drive is available, repeat those edits from a clone stored there. Otherwise, report that case
as not verified.

## 7. Standard mode (FR-002, FR-008, SC-004)

1. Run the dev `down` command, then `docker compose up --build`. **Expect**: the app works, the frontend
   is served by Nginx, and the task is still there.
2. Edit a frontend and an API source file. **Expect**: the running app does not change.
3. In a temporary fresh clone, with the original stack stopped, copy `.env.example` to `.env` and run
   `docker compose up --build`. Use a different directory name so it gets a new, empty database volume.
   **Expect**: the app starts with no other steps.

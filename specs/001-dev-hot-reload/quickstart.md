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
docker compose -f docker-compose.dev.yml config | grep 'published:'
git diff main --stat -- docker-compose.yml .env.example api/Dockerfile
git diff main -- frontend/Dockerfile
```

**Expect**: the first command succeeds, the second lists only ports 8000 and 3000, the third prints nothing, and the
fourth shows only the split of `build` into `deps` and `build`.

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
4. Save changes to two components at once. **Expect**: the tab settles on the final state of both.
5. Change `frontend/public/favicon.svg`, then refresh. **Expect**: the new file is served without a
   rebuild.
6. Make 10 component or style edits. **Expect**: all appear, at least 9 within 2 seconds.
7. Stop development mode, add a type error such as `export const oops: number = "text";` to
   `frontend/src/utils.ts`, and start it again. **Expect**: the app starts.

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
curl -i -X POST http://localhost:8000/tasks -H 'Content-Type: application/json' \
  -d '{"title":"a","priority":"low","dueDate":5}'
curl -s -o /dev/null http://localhost:8000/tasks
docker compose -f docker-compose.dev.yml stop db
curl -i --max-time 60 http://localhost:8000/tasks
docker compose -f docker-compose.dev.yml start db
docker compose -f docker-compose.dev.yml ps db
git status --short
```

**Expect**: a 400 response with no internal type names or parser details; then a 500 response with no
exception, stack trace, or connection details; full details of the 500 in the API log; no host port listed for `db`; and no build output in the working tree. If the last request times out, the check has failed.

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
3. Commit the feature files, because a clone contains only committed work. Stop the original stack, then
   clone this branch into a temporary directory with a different name so it gets its own empty database
   volume. Copy `.env.example` to `.env` and run `docker compose up --build`. **Expect**: the app starts
   with no other steps.
4. In that clone only, run `docker compose down -v`, then start development mode using only the README
   (SC-003). **Expect**: the app starts with one command. Run `down -v` in the clone again when finished.

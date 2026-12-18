# Setup
1. Clone the repository to your local machine.
2. Navigate to the project directory.
3. Run `cp .env.example .env` to create an initial .env file.
4. Adjust `.env`, if needed. Defaults work for local Docker.
5. Run `docker compose up --build` to start the application.
6. Navigate to http://localhost:3000 to access the frontend.

Note: the API is available through http://localhost:8000/tasks with healthchecks at http://localhost:8000/health

# Development (hot reload)
Run `docker compose -f docker-compose.dev.yml up --build` instead of step 5. The frontend is then served by the Vite dev server on http://localhost:3000, and edits under `frontend/src` apply in the browser without a reload.

- `docker-compose.dev.yml` includes `docker-compose.yml` and overrides only the `frontend` service; `db` and `api` are unchanged.
- `VITE_API_BASE_URL` is read at dev-server start rather than baked in at build time; restart the `frontend` service after changing it.
- After changing `frontend/package.json`, add `--renew-anon-volumes` (`-V`) so the container's `node_modules` is rebuilt.
- Both stacks share the same project name and database volume; starting one replaces the other's containers.

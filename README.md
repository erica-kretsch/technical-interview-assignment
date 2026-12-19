# Setup
1. Clone the repository to your local machine.
2. Navigate to the project directory.
3. Run `cp .env.example .env` to create an initial .env file.
4. Adjust `.env`, if needed. Defaults work for local Docker.
5. Run `docker compose up --build` to start the application.
6. Navigate to http://localhost:3000 to access the frontend.

Note: the API is available through http://localhost:8000/tasks with healthchecks at http://localhost:8000/health

# Development mode
Development mode runs the app at the same addresses, but applies code changes while it is running. Changes saved in `frontend/src` appear in the browser without a refresh, and changes saved in `api/src` take effect within a few seconds. API errors appear in the `docker compose` output. Complete steps 1-4 of the setup first.

- Start: `docker compose -f docker-compose.dev.yml up --build`
- Stop: `docker compose -f docker-compose.dev.yml down`

Both modes use the same ports and task data, so stop one before starting the other. To stop the standard app, run `docker compose down`. Your tasks are kept when you switch.

Some changes need an extra step:
- **Dependencies, `frontend/index.html`, or tool configuration:** stop development mode and start it again with the command above.
- **Files in `frontend/public`:** refresh the browser.
- **Scripts in `db`:** these only run when the database is first created, so changes are not applied to an existing one.

If saved changes are not detected, add `DEV_USE_POLLING=true` to `.env` and restart development mode. This may be necessary on Windows, mainly when the repository is on a Windows drive instead of the WSL filesystem.

If development mode does not start, check the output for API compile errors. The API code must compile at startup.

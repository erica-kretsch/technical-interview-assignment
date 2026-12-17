# Setup
1. Clone the repository to your local machine.
2. Navigate to the project directory.
3. Run `cp .env.example .env` to create an initial .env file.
4. Adjust `.env`, if needed. Defaults work for local Docker.
5. Run `docker compose up --build` to start the application.
6. Navigate to http://localhost:3000 to access the frontend.

Note: the API is available through http://localhost:8000/tasks with healthchecks at http://localhost:8000/health

# Task Manager Constitution

## Core Principles

### I. One-Command Startup

On a fresh clone, with `.env` copied from `.env.example`, `docker compose up --build` MUST start
the app with no other manual steps. Any new required setting MUST have a working local default in
`.env.example`.

### II. Isolated Development Tooling

Development tooling MUST live in separate files and MUST NOT change how production compose
behaves. Development compose files MUST be opted into explicitly. They MUST NOT use a name that
Compose loads automatically, such as `docker-compose.override.yml`.

Rationale: an auto-loaded override would silently change what `docker compose up --build` runs.

### III. Private Database

The database MUST NOT be reachable from the host. No compose file, including development ones, may
publish a database port or put the database on the host network.

### IV. No Committed Secrets

Secrets MUST NOT be committed. Clearly marked placeholders, such as those in `.env.example`, MAY be
committed. `.env` MUST remain ignored by git.

### V. Opaque API Errors

API errors MUST NOT expose internal details to the client. This includes exception messages, stack
traces, SQL, connection details, and internal type names.

### VI. Observed Behavior Defines Done

A change is done only when its behavior has been observed in the running stack. Passing builds and
automated tests are useful evidence but MUST NOT replace that observation.

### VII. Smallest Working Change

The smallest change that works SHOULD be preferred; a larger one MUST be justified. Every new
dependency MUST have a stated reason.

## Project Constraints

- `docker-compose.yml` is the production compose file. It defines the `db`, `api`, and `frontend`
  services.
- `.env.example` is the committed reference for the environment variables the stack needs.

## Development Workflow

- Plans MUST be checked against the Core Principles before implementation begins.
- Changes to compose files, Dockerfiles, environment variables, or database initialization MUST be
  verified against Principle I from a fresh clone with an empty database volume.
- Completed work MUST state what was observed in the running stack. Anything not verified MUST be
  reported as such.

## Governance

- **Authority**: This constitution takes precedence over other project practices. A conflict MUST be
  resolved by changing the work or amending the constitution, not by ignoring the principle.
- **Amendments**: Amendments MUST be made by editing this file, with the reason stated in the commit
  message and the version and amendment date updated.
- **Versioning**: MAJOR for removing or incompatibly redefining a principle, MINOR for adding or
  materially expanding one, PATCH for clarifications that do not change meaning.
- **Compliance**: Every plan and review MUST check compliance with the Core Principles. Exceptions
  MUST be documented with their justification.

**Version**: 1.0.0 | **Ratified**: 2026-12-18 | **Last Amended**: 2026-12-18

# Tasks: Hot Reloading for Local Development

**Input**: Design documents from `/specs/001-dev-hot-reload/`

**Prerequisites**: plan.md, spec.md, research.md, contracts/dev-mode.md, quickstart.md

**Tests**: The spec does not request automated tests. Each story ends with checks in the running stack,
as Principle VI of the constitution requires.

**Organization**: Tasks are grouped by user story so each can be delivered and checked separately.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: The user story the task belongs to
- All paths are relative to the repository root

**Safety**: Both modes share the existing `db-data` volume. Never run `down -v` against this repository's
stack; T013 uses it only inside its temporary clone. Revert every temporary source edit made during a check.

---

## Phase 1: Setup

**Purpose**: Confirm the starting point

- [X] T001 Confirm Docker is running, `.env` exists, ports 3000 and 8000 are free, and `docker compose -f docker-compose.yml config --quiet` succeeds; stop if any check fails

---

## Phase 2: Foundational

**Purpose**: Create the opt-in compose structure both reload stories need

- [X] T002 Create `docker-compose.dev.overrides.yml` with an empty `services: {}` mapping and a comment saying to run `docker-compose.dev.yml` instead
- [X] T003 Create `docker-compose.dev.yml` with the single `include` entry shown under "Compose files" in `specs/001-dev-hot-reload/plan.md`, then confirm `docker compose -f docker-compose.dev.yml config --quiet` succeeds

**Checkpoint**: The dev entry file loads and matches standard mode

---

## Phase 3: User Story 1 - See frontend edits immediately (Priority: P1) 🎯 MVP

**Goal**: Saved frontend changes appear in the open tab without a refresh, rebuild, or restart.

**Independent Test**: Start development mode, change visible text and a style, and see both in the open
tab. The API can still use its production image at this point.

- [X] T004 [US1] Add the `frontend` service to `docker-compose.dev.overrides.yml` using every setting in the "Frontend overrides" table and the `frontend` row of "Optional polling" in `specs/001-dev-hot-reload/plan.md`
- [X] T005 [US1] Start development mode and complete section 3 of `specs/001-dev-hot-reload/quickstart.md` in a browser, recording the timing of 10 edits and fixing `docker-compose.dev.overrides.yml` if a check fails
- [X] T006 [US1] Add a "Development mode" section to `README.md` with the start, stop, and mode-switching commands from `specs/001-dev-hot-reload/contracts/dev-mode.md`, stating that dependency, `index.html`, and tool configuration changes need a restart with `--build`
- [X] T017 [US1] Split the `build` stage of `frontend/Dockerfile` into `deps` and `build`, target `deps` in `docker-compose.dev.overrides.yml`, and repeat section 3 of `specs/001-dev-hot-reload/quickstart.md`, including starting with a type error (added after the T001-T006 review)

**Checkpoint**: Frontend hot reloading works and is documented

---

## Phase 4: User Story 2 - See API edits without rebuilding (Priority: P2)

**Goal**: Saved API changes take effect without a manual rebuild or restart, and tasks are kept.

**Independent Test**: Change a validation message and see it in the next invalid request.

- [ ] T007 [US2] Add the `api` service to `docker-compose.dev.overrides.yml` using every setting in the "API overrides" table and the `api` row of "Optional polling" in `specs/001-dev-hot-reload/plan.md`
- [ ] T008 [US2] Restart development mode and complete sections 2 and 4 of `specs/001-dev-hot-reload/quickstart.md`, recording the timing of 10 edits, confirming the `Production` environment in the log, and fixing `docker-compose.dev.overrides.yml` if a check fails
- [ ] T009 [US2] Complete section 5 of `specs/001-dev-hot-reload/quickstart.md`, confirming that actual 400 and 500 responses expose no internal details, the details of the 500 are in the API log, the database has no host port, and no build output appears under `api/src/`
- [ ] T010 [US2] Update the "Development mode" section of `README.md` to say that API changes also reload and that `db/` script changes are not applied to an existing database

**Checkpoint**: Frontend and API reloading both work

---

## Phase 5: User Story 3 - Keep standard mode unchanged (Priority: P3)

**Goal**: The existing setup steps still give the same production-style app.

**Independent Test**: Follow the existing README steps on a fresh clone, then edit source and confirm the
running app does not change.

- [ ] T011 [US3] Confirm `git diff main --stat -- docker-compose.yml .env.example api/Dockerfile` is empty, and `git diff main -- frontend/Dockerfile` shows only the split of `build` into `deps` and `build`
- [ ] T012 [US3] Complete steps 1 and 2 of section 7 of `specs/001-dev-hot-reload/quickstart.md` to confirm that `docker-compose.yml` runs with no development behavior after development mode has been used
- [ ] T013 [US3] Commit the feature files with the user's approval, then complete steps 3 and 4 of section 7 of `specs/001-dev-hot-reload/quickstart.md` to start both modes from a fresh clone in a differently named temporary directory, and remove only that clone's containers and volumes

**Checkpoint**: Standard mode is confirmed unchanged

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Finish optional polling and the final checks

- [ ] T014 Document `DEV_USE_POLLING=true` in the "Development mode" section of `README.md`, saying it may be necessary on Windows, mainly when the repository is on a Windows drive instead of the WSL filesystem, and that development mode must be restarted after changing it
- [ ] T015 Complete section 6 of `specs/001-dev-hot-reload/quickstart.md`, reporting the Windows drive case as not verified if it cannot be run
- [ ] T016 Follow the finished "Development mode" section of `README.md` exactly as written, and confirm with section 1 of `specs/001-dev-hot-reload/quickstart.md` and `git status --short` that the configuration is valid and no temporary edits remain

---

## Dependencies & Execution Order

```text
Setup (T001)
  └─> Foundational (T002 → T003)
        ├─> US1 (T004 → T005 → T006 → T017)
        └─> US2 (T007 → T008 → T009 → T010)
              US1 and US2 ─> US3 (T011 → T012 → T013) ─> Polish (T014 → T015 → T016)
```

- **US1 and US2** are functionally independent. Both edit `docker-compose.dev.overrides.yml` and
  `README.md`, so do them in order. If US2 is done first, T010 must create the README section.
- **US3** can be checked after either story, but the final check must come after both.

### Parallel Opportunities

No tasks are marked [P]. The implementation tasks share two files, and the checks share the same ports
and database volume, so running them together would cause conflicts. This applies within each story too.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete T001 to T006 and T017.
2. Run T011 to T013 before releasing, because standard mode must stay unchanged. T012 and T013 then cover
   only the frontend edits and the README as they stand.

### Incremental Delivery

1. Add frontend reloading (US1) and check it.
2. Add API reloading (US2) and check it.
3. Confirm standard mode (US3), then finish polling and documentation.

---

## Notes

- A check that was not run must be reported as not verified, not marked complete.
- Commit after each phase if the user has asked for commits. T013 needs the feature files committed.

# Feature Specification: Hot Reloading for Local Development

**Feature Branch**: `sdd-hmr`

**Created**: 2026-12-18

**Status**: Draft

**Input**: User description: "add hot reloading for local development"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - See frontend edits immediately (Priority: P1)

A developer runs the full app in development mode, edits a frontend source file, and sees the result
in the open browser tab without rebuilding, restarting, or manually refreshing.

**Why this priority**: Frontend work involves the most frequent small edits, and today each one
requires rebuilding the app. This story is useful on its own.

**Independent Test**: Start development mode, open the app, change visible text and a style, and
confirm both appear in the open tab with no other action.

**Acceptance Scenarios**:

1. **Given** development mode is running and the app is open, **When** the developer saves a change
   to a component, **Then** the open tab shows it without a manual refresh.
2. **Given** text has been typed into the new task form, **When** the developer saves a style
   change, **Then** the style updates and the typed text remains.
3. **Given** the developer saves a file with a syntax error, **When** the update is processed,
   **Then** the error is shown to the developer, and saving a fix restores the app without a
   restart.

---

### User Story 2 - See API edits without rebuilding (Priority: P2)

A developer edits API source code and the running API picks up the change by itself, so the next
request uses the new behavior.

**Why this priority**: It completes the fast feedback loop across the app, but API edits are less
frequent and a short restart is acceptable.

**Independent Test**: Start development mode, change a validation message, and confirm a later
invalid request returns the new message with no manual command.

**Acceptance Scenarios**:

1. **Given** development mode is running, **When** the developer saves an API source change,
   **Then** the API applies it and later requests show the new behavior.
2. **Given** tasks exist, **When** the API reloads, **Then** those tasks are still present.
3. **Given** the developer saves API code that does not compile, **When** the reload is attempted,
   **Then** the error appears in the development output, and saving a fix restores the API without a
   manual restart.

---

### User Story 3 - Keep standard mode unchanged (Priority: P3)

Standard mode is the app started by the existing setup steps. A person who follows those steps gets the same production-style app as before, with no
development behavior.

**Why this priority**: This protects existing behavior rather than adding value by itself. It is
still a required condition for releasing either of the other stories.

**Independent Test**: On a fresh clone, follow the existing setup steps, confirm the app works, then
edit a source file and confirm the running app does not change.

**Acceptance Scenarios**:

1. **Given** a fresh clone with the example settings copied, **When** standard mode is
   started, **Then** the app starts with no additional steps and no development tooling active.
2. **Given** development mode was used and stopped, **When** standard mode is started,
   **Then** the production-style app runs with no development behavior.

### Edge Cases

- **Several files saved at once**: the app settles on the final saved state.
- **API request during a reload**: the request may fail briefly, but the API recovers by itself.
- **Dependency added or removed**: hot reloading need not apply it. The documentation states how to
  refresh the development environment.
- **Database initialization script changed**: hot reloading does not apply it or alter existing data.
- **Standard mode already running**: the two modes are not expected to run together. The
  documentation states how to switch between them.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Developers MUST be able to start the complete app in development mode with one
  documented command, after the existing settings-file setup.
- **FR-002**: Development mode MUST be explicitly requested and MUST NOT activate when standard
  mode is started.
- **FR-003**: In development mode, saved changes to frontend components and styles MUST appear in an
  open browser tab without a manual refresh, rebuild, or restart. Changes to the HTML entry page or tool
  configuration MAY require restarting development mode. Changes to static files MAY require a manual
  refresh.
- **FR-004**: Frontend style changes MUST preserve unsaved input on the page.
- **FR-005**: In development mode, saved API source changes MUST take effect without a manual
  rebuild or restart.
- **FR-006**: After an invalid edit, development mode MUST show the error to the developer and
  recover once a valid edit is saved.
- **FR-007**: Reloading MUST NOT delete or reset stored tasks.
- **FR-008**: Adding development mode MUST NOT change the behavior of standard mode or require
  additional setup for it.
- **FR-009**: The database MUST NOT be reachable from the host in development mode.
- **FR-010**: API error responses in development mode MUST NOT expose internal details. Developers
  MUST be able to find those details in the development output.
- **FR-011**: The app and API MUST be available at the same local addresses in both modes.
- **FR-012**: The README MUST explain how to start and stop development mode, switch modes, apply
  dependency and configuration changes, and turn on the optional file-detection setting, which may be necessary on
  Windows.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: At least 9 of 10 consecutive valid frontend edits appear in the open tab within 2
  seconds of saving, and all 10 appear without manual action.
- **SC-002**: At least 9 of 10 consecutive valid API edits take effect within 10 seconds of saving,
  and all 10 take effect without manual action.
- **SC-003**: A developer can go from a fresh clone to a running development environment using only
  the README, with no more than one command beyond the existing settings-file setup.
- **SC-004**: The existing setup steps work on a fresh clone with no added or changed steps.
- **SC-005**: All tasks present before 10 consecutive reloads are present afterward.

## Assumptions

- "Hot reloading" covers both the frontend and the API. A brief automatic API restart is acceptable;
  preserving the API's in-memory state is not required.
- Development mode runs the full app in containers, so developers need no extra tools on the host.
- Timing criteria apply after the initial startup, with the source stored on a filesystem that
  reports file changes to the containers, such as the Linux filesystem when using WSL2.
  Other filesystems may need an optional setting and may reload more slowly.
- Both modes may use the same local task data.
- Automatic test runs, debugger integration, and live database schema changes are out of scope.

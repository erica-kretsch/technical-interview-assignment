# Research: Hot Reloading for Local Development

## 1. Compose structure

**Decision**: `docker-compose.dev.yml` has one `include` entry whose `path` lists `docker-compose.yml`
and then `docker-compose.dev.overrides.yml`.

**Rationale**: It works on the installed Compose version, keeps a short start command, and is the
[documented way](https://docs.docker.com/compose/how-tos/multiple-compose-files/include/) to customize an
included file.

**Evidence**: On Compose v2.38.1, `config` accepts this structure and renders the merged services.

**Alternatives considered**:

- *Inline overrides in the including file*: the original request, and needs only one file. Compose
  v2.38.1 rejects it with `conflicts with imported resource`. The
  [current source](https://github.com/compose-spec/compose-go/blob/main/loader/include.go) merges the
  definitions, and a [third-party report](https://github.com/VirtusLab/sandcat/pull/134) says v5 accepts
  it. Rejected so that contributors do not have to upgrade.
- *Two `-f` flags*: needs no entry file but makes every command longer.
- *`docker-compose.override.yml`*: loads automatically, which Principle II prohibits.

## 2. Dev images

**Decision**: Target the existing `build` stage for the API. Split the frontend's `build` stage into `deps`
and `build`, and target `deps`. Set distinct image names.

**Rationale**: These stages already contain the required tools and packages. Targeting the frontend's
original `build` stage ran `npm run build` first, so a type error stopped dev mode from starting. The API
gains nothing from a split because `dotnet watch` cannot start code that does not compile. Without distinct names,
both modes would tag the same image, and a later `docker compose up` without `--build` could start the
dev image.

**Alternatives considered**:

- *`Dockerfile.dev`*: also avoids the production build, but must be kept in step with the original.
- *Build argument that skips the build*: puts a development switch in a production file, and setting it for
  production would break the image build.

## 3. API reloading

**Decision**: `dotnet watch --non-interactive run --no-launch-profile`, with hot reload left on.

**Evidence**: Tested with SDK 10.0.405 on a copy of the API, outside Docker and without a terminal:

| Check | Hot reload | `--no-hot-reload` |
|-------|------------|-------------------|
| Changed validation message live | 2 s | 2 s |
| New route in `Program.cs` live | 2 s, by automatic restart | 1 s |
| API while code did not compile | Kept serving the last good version | Unavailable |
| Recovery after a fix | 1 s | 4 s |

**Rationale**: Hot reload met the requirements and stayed available during compile errors.

**Alternatives considered**: `--no-hot-reload` is simpler but goes down on every compile error.

## 4. API environment

**Decision**: Set `ASPNETCORE_ENVIRONMENT=Production` and skip the launch profile.

**Rationale**: `launchSettings.json` sets `Development`, which loads the in-memory repository and turns
on the developer exception page. That would break FR-007 and FR-010. The test above confirmed that the
API reports `Production` when the profile is skipped.

**Evidence**: In the standard containers, stopping the database after a successful request gave a 500 with
an empty body in under a second, and the details went to the API log. The quickstart repeats this check in
development mode.

## 5. Build output

**Decision**: Set `ArtifactsPath=/tmp/artifacts` and mount the source read-only.

**Rationale**: Otherwise the container would write root-owned `bin` and `obj` directories into the
working tree. In the test, all output went to the artifacts path, nothing was added to the source, and
a conflicting file left in `obj` was ignored.

**Alternatives considered**: Volumes over `bin` and `obj` still create directories on the host.

## 6. Frontend reloading

**Decision**: Run the Vite dev server on port 3000 and mount only `src` and `public`.

**Rationale**: The existing React plugin supplies component updates, and Vite replaces styles in place.
Using the production port keeps the URL and CORS settings unchanged. Mounting these directories avoids
hiding the image's `node_modules`.

**Alternatives considered**:

- *Mount all of `frontend`*: needs a volume for `node_modules`, which can become stale.
- *Mount `index.html` by itself*: editors that save by replacing the file break single-file mounts.

## 7. File change detection

**Decision**: Use native file events by default. Let developers turn on polling for both watchers with
`DEV_USE_POLLING=true` in `.env`.

**Rationale**: Native events are faster and use less CPU, and they suit this repository's location on the
WSL2 Linux filesystem. Docker Desktop generally does not deliver change events from Windows drives to
Linux containers, so reloading could silently fail there without polling.

**Alternatives considered**:

- *Polling always on*: costs every developer CPU time to support one setup.
- *PowerShell script*: would still need the Compose variable, adds a second way to start the app, and
  targets Windows when the deciding factor is where the repository is stored.

**Open check**: Reloading from a Windows drive has not been tested.

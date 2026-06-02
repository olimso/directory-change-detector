# Directory Change Detector

A web app that detects changes in a local directory by comparing file **content hashes** across runs. Point it at a directory, and on each subsequent analysis it reports what was added, modified, or deleted since the last time you looked.

Change detection is based on the **SHA-256 hash of each file's bytes** — not timestamps — so it stays reliable across copies, moves, and other operations that touch `LastWriteTime` without changing content.

## Stack

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Frontend:** Next.js (TypeScript, App Router)
- **Persistence:** JSON snapshot files on disk — no database

## Project structure

```
.
├── backend/     ASP.NET Core Web API
└── frontend/    Next.js UI
```

## Running locally

### Backend

```bash
cd backend
dotnet run        # serves the API (see launchSettings.json for the port)
```

### Frontend

```bash
cd frontend
npm install
npm run dev       # http://localhost:3000
```

Start the backend first, then the frontend. The UI talks to the API and is allowed via CORS from `http://localhost:3000`.

## How it works

1. Enter a directory path in the UI and click **Analyze**.
2. The frontend `POST`s the path to the API.
3. The backend recursively scans the directory, hashing every file, and loads the previous snapshot (if any).
4. It diffs current state against the snapshot and saves a fresh snapshot.

- **First run:** records an initial snapshot and reports `isFirstRun: true`.
- **Later runs:** reports the changes below.

### What gets reported

- **Added** — new files
- **Modified** — files whose content hash changed (versioned: `v1 → v2 → …`)
- **Deleted** — files **and** deleted subdirectories, in one list

For a deleted directory subtree, only the **top-most** removed directory is reported (e.g. deleting `a/b/c` reports `a`, not every nested level).

## API

```
POST /api/analysis
Body:     { "directoryPath": "/some/path" }
Response: {
  isFirstRun, directoryPath, analyzedAt,
  added[], modified[], deleted[],
  totalTrackedFiles
}
```

## Design decisions

- **Content hashing over timestamps.** A file counts as *modified* only when its SHA-256 changes, so the tool is immune to timestamp-only changes (copies, touches, restores).
- **Snapshots are keyed by the normalized, lower-cased directory path** (`backend/snapshots/<hash>.json`), so the same directory maps to the same snapshot across runs regardless of path casing.
- **Files that can't or shouldn't be hashed are skipped silently:** hidden and system files/directories (default enumeration behavior), entries the user has no permission to read (`IgnoreInaccessible`), and symbolic links (to avoid following links out of the tree or into cycles).
- **Added directories are deliberately not reported.** A new directory is only meaningful through its files, which already appear under *Added*; an empty new directory carries no useful signal. Deleted directories *are* reported, because an empty directory's removal would otherwise leave no trace.
- **Deleted subtrees collapse to their top-most directory** — deleting `a/b/c` reports `a`, not every nested level — to keep the output readable.

## Limitations & possible improvements

- **No automated tests yet.** The diff logic (added / modified / deleted / nested-deletion collapsing) is unit-testable and would be the first thing to add, along with fuller API documentation.
- **Renames and moves aren't recognized as such.** Renaming a file or folder shows up as a *delete* of the old path plus an *add* of the new one, since the relative path is the identity key. Because content hashes are already computed, a future version could match identical hashes across the add/delete sets to detect moves.
- **Special files aren't explicitly handled.** Sockets, FIFOs, and device files are not filtered out; hashing one could error (and is then skipped) or block.
- **The 100-file / 50 MB-per-file assumptions are not enforced** in code — there is no guard rejecting oversized inputs.
- **Analysis is synchronous and can't be cancelled.** A large directory blocks the request until the scan finishes. A **Stop / Cancel button** in the UI — wired to a `CancellationToken` through the analyzer — would let the user abort a long-running scan and give better feedback.
- **No concurrency control on snapshot files.** Two analyses of the same directory at once could race on read/write, and a file may change between being hashed and the snapshot being saved (TOCTOU).
- **Snapshots are never cleaned up** — the `snapshots/` directory grows as new paths are analyzed.
- **Only content is tracked** — not permissions, size, or timestamps — and a deleted-then-re-added file resets its version to `v1`.
- **Single-user, manually triggered, no authentication** and no background watcher — so it should not be exposed publicly.

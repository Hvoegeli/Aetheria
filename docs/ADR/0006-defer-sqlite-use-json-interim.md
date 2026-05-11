# ADR-0006: Defer SQLite, use JSON-file interim for SaveRepository at smoke-test phase

- **Status:** accepted
- **Date:** 2026-05-01
- **Authors:** Claude Code (with Harrison)
- **Touches PRD §:** 17.1
- **Related Open Question:** none

## Context

CLAUDE.md locks the tech stack: "SQLite for local save state (via SQLite-net or equivalent)." TASK-0003 spec mirrors this. But TASK-0003 acceptance also requires a working `SaveRepository` API with Load/Save/StampDeath round-trip — and right now there's no API at all (just a skeleton that throws `NotImplementedException`).

Adding SQLite-net to a Unity 2022 project is non-trivial:
- Pull `com.gilzoide.sqlite-net` (or equivalent) via OpenUPM scoped registry, OR vendor sqlite-net source files into `Assets/Plugins/`.
- Configure native SQLite binaries for each target platform (macOS .bundle, iOS .a, Android .so for ARMv7+ARM64). Each requires a Plugin Inspector pass to mark Editor/Standalone/iOS/Android availability.
- Verify IL2CPP linking doesn't strip SQLite P/Invoke shims (may need a `link.xml`).

That's a half-day of plumbing for zero visible progress. Meanwhile the smoke test needs *some* persistent store so player position survives Play→Stop→Play and so we can prove the SaveRepository contract works end-to-end.

## Decision

Implement `SaveRepository` with a **JSON-file backend at `Application.persistentDataPath/save.json`** as a smoke-test interim. Migrate to SQLite at TASK-0003b when actual gameplay needs structured/queryable persistence (companion permadeath stamping at scale, market state, quest journal, etc.) — likely once we leave smoke-test territory and start TASK-0102 / TASK-0104 / TASK-0203.

The `SaveRepository` *public API* is identical regardless of backend. Callers in feature code never reference SQLite or JSON directly — they call `SaveRepository.Instance.Load()` / `Save(state)` / `StampDeath(id)`. Swapping the backend is a single-file change behind that API.

## Options considered

### Option A — SQLite-net now (per locked tech stack)

- **Pro:** matches CLAUDE.md tech stack literally; no follow-up migration.
- **Con:** half-day of dependency plumbing for the smoke-test phase. Native binary configuration is fragile; first-time setup often needs trial and error per platform.
- **Con:** smoke test doesn't need relational queries — JSON is sufficient for "load player position, save player position."

### Option B — JSON file interim, migrate to SQLite at TASK-0003b `[chosen]`

- **Pro:** unblocks the SaveRepository round-trip immediately, with zero new dependencies.
- **Pro:** demonstrates the API contract end-to-end. Feature code can start using SaveRepository today; migration to SQLite is invisible to callers.
- **Pro:** Application.persistentDataPath is platform-portable (macOS, iOS, Android, Windows all work out of the box).
- **Con:** deviates from locked stack — requires this ADR.
- **Con:** JSON parses are O(n) on every load; doesn't scale to thousand-row save data. Fine for smoke test; problem at TASK-0203 (market state).

### Option C — PlayerPrefs interim

- **Pro:** trivial; no file I/O.
- **Con:** **explicitly prohibited by CLAUDE.md** ("Never call PlayerPrefs or any other untyped key-value store for game state").

## Chosen option and rationale

**Option B.** The migration cost from JSON-backed SaveRepository to SQLite-backed SaveRepository is one file. The blocker today is "no SaveRepository contract works at all," not "the storage backend is wrong." Solve the blocker, defer the optimization.

## Consequences

- **Positive:**
  - SaveRepository round-trip works today; feature code can start depending on it.
  - GameState becomes persistent — closing the game preserves player position.
  - Migration to SQLite is a localized change behind the API.
- **Negative / costs:**
  - Tech stack drift in the interim. Anyone reading CLAUDE.md sees "SQLite" but the code is JSON. Mitigated by: this ADR's existence and a comment in `SaveRepository.cs` pointing at it.
  - JSON file save grows linearly with state size. Smoke-test scope is fine; TASK-0203 (market state across regions) will hit slowness.
- **What we'll watch for:**
  - Save file size grows past ~100 KB → time to migrate.
  - Anyone bypassing the API to write state directly → still prohibited by CLAUDE.md.
  - First time we want a query like "all companions where deathStampedAt is not null" → SQLite migration becomes load-bearing.

## Implementation notes

- `SaveRepository.cs` uses `JsonUtility` for serialization (Unity-built-in, fast, works with `[Serializable]` types).
- Save file path: `Application.persistentDataPath + "/save.json"`. On macOS that's `~/Library/Application Support/Voegeli Studio/Aetheria Reborn/save.json`. On Android: app-private storage.
- Atomic writes: write to `save.json.tmp`, then move-rename to `save.json` to survive partial-write crashes.
- `StampDeath(companionId)` is one-way: once stamped, the entry can't be removed by `Save()` calls. This protects the permadeath invariant.
- TASK-0003b will add SQLite-net + native binaries + replace the JSON backend with SQLite queries. Public API of SaveRepository must not change.

## References

- ADR-0001 — Record architecture decisions.
- TASK-0003 — Wire SQLite save layer (this ADR pivots TASK-0003 to a JSON-interim, defers full SQLite to TASK-0003b which will be added when needed).
- CLAUDE.md "Tech stack" — the constraint this ADR is the documented exception to.
- PRD §9.2 — companion permadeath stamping (the StampDeath invariant).

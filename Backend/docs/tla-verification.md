# TLA+ Verification Guide

Formal models live in `Backend/specs/tla/` (plus a minimal smoke test at
the `Backend/` root). They model the enrollment and student-update
handlers in `StudentCrm.Api` / `StudentCrm.Infrastructure` / `StudentCrm.Domain`
and are checked exhaustively with the TLC model checker. This guide covers
running TLC locally and in CI; see the [README](../README.md) for why TLA+
is used.

## Prerequisites

- **Java JDK** — any recent LTS distribution, e.g. Eclipse Temurin or
  Azul Zulu. Check it is on your `PATH`:
  ```powershell
  java -version   # PowerShell / Bash
  ```
- **`tla2tools.jar`** — verified location: `Backend/tla2tools.jar`
  (i.e. `./tla2tools.jar` when your working directory is `Backend/`).
  The jar is **gitignored** (`.gitignore`: `tla2tools.jar`), so it is
  not committed: download the current `tla2tools.jar` from the TLA+
  Tools site (https://tla-plus.github.io/) and place it at that path.
  Verify it is present before running:
  ```powershell
  Test-Path .\tla2tools.jar   # PowerShell; use ls ./tla2tools.jar in Bash
  ```

All commands below assume your working directory is `Backend/` (the
directory containing `README.md` and `tla2tools.jar`).

## Spec inventory

| Spec | Invariants checked | What it models |
|------|--------------------|----------------|
| `specs/tla/StudentCrm.tla` / `StudentCrm.cfg` | `TypeOk`, `NoOverbooking`, `TenantIsolation`, `UniqueNaturalKey`, `NoLostUpdate` | Enrollment (check-then-claim with an `xmin` guard, capacity `MaxSeats = 2`) and student updates (version-guarded commit) for 2 tenants / 2 requests, with `CHECK_DEADLOCK TRUE`. |
| `specs/tla/LostUpdate.tla` / `LostUpdate.cfg` | `TypeOK`, `NoLostUpdate`, `TenantIsolation` | Focused lost-update model: two admins fetch a row version, then try to commit; a stale fetch ends in `Conflict` and may retry, instead of overwriting a committed value. |
| `Test.tla` / `Test.cfg` | `Inv` (`x >= 0`) | Minimal smoke test: `x` starts at 0 and increments, with `CHECK_DEADLOCK FALSE`. It only checks the toolchain works; it is not a production model. |

## How to run TLC

Run `tlc2.TLC` against a `.tla` / `.cfg` pair, passing `-workers auto`
to use all available cores:

### PowerShell (Windows)

```powershell
java -jar .\tla2tools.jar tlc2.TLC .\specs\tla\StudentCrm.tla -config .\specs\tla\StudentCrm.cfg -workers auto
java -jar .\tla2tools.jar tlc2.TLC .\specs\tla\LostUpdate.tla -config .\specs\tla\LostUpdate.cfg -workers auto
java -jar .\tla2tools.jar tlc2.TLC .\Test.tla -config .\Test.cfg -workers auto
```

### Bash (Linux / macOS)

```bash
java -jar ./tla2tools.jar tlc2.TLC ./specs/tla/StudentCrm.tla -config ./specs/tla/StudentCrm.cfg -workers auto
java -jar ./tla2tools.jar tlc2.TLC ./specs/tla/LostUpdate.tla -config ./specs/tla/LostUpdate.cfg -workers auto
java -jar ./tla2tools.jar tlc2.TLC ./Test.tla -config ./Test.cfg -workers auto
```

### All specs at once

```powershell
# PowerShell
foreach ($pair in @(
  @(".\specs\tla\StudentCrm.tla", ".\specs\tla\StudentCrm.cfg"),
  @(".\specs\tla\LostUpdate.tla", ".\specs\tla\LostUpdate.cfg"),
  @(".\Test.tla", ".\Test.cfg"))) {
  java -jar .\tla2tools.jar tlc2.TLC $pair[0] -config $pair[1] -workers auto
  if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
```

```bash
# Bash
for pair in "specs/tla/StudentCrm.tla specs/tla/StudentCrm.cfg" \
            "specs/tla/LostUpdate.tla specs/tla/LostUpdate.cfg" \
            "Test.tla Test.cfg"; do
  set -- $pair
  java -jar ./tla2tools.jar tlc2.TLC "./$1" -config "./$2" -workers auto || exit 1
done
```

## Reading output and debugging

- **Passing run** — TLC ends with `Model checking completed. No error
  has been found.` and reports each invariant holding, e.g.
  `Invariant NoOverbooking holds.` A non-zero exit code means failure.
- **Invariant violation** — TLC prints `Invariant <name> violated.` and
  a counterexample trace: the sequence of actions and variable values
  leading to the failing state. Read the last action before the failure
  and the state it produced; that interleaving is the bug to fix in the
  spec or the implementation. TLC also writes a `*_TTrace_*.tla` file
  next to the spec describing the trace.
- **Deadlock** — `CHECK_DEADLOCK TRUE` (in `StudentCrm.cfg`) reports a
  state with no next action that is not terminal; `FALSE` skips this check.
- **Syntax / parse errors** — reported before model checking starts;
  fix the `.tla`/`.cfg` and re-run. TLC writes generated `states/`,
  `*.st`, `*.fp`, and trace files next to the spec; these are gitignored
  and regenerated on every run, so a stale `states/` directory is not a
  source of truth — delete it if a run looks inconsistent.

## CI

There is currently **no CI pipeline** in this repo (no `.github/`), so
the snippet below is illustrative, not wired up. When wiring TLC into CI,
provision the JDK and `tla2tools.jar` first (the jar is gitignored, so
cache/download it in CI rather than committing it), then run the loop
above and fail the job on any non-zero TLC exit:

```yaml
# Illustrative GitHub Actions job — not yet in this repo
- uses: actions/setup-java@v4
  with:
    distribution: temurin
    java-version: 17
- run: |
    # Provision ./tla2tools.jar here (download + cache; keep version pinned).
    cd Backend
    for pair in "specs/tla/StudentCrm.tla specs/tla/StudentCrm.cfg" \
                "specs/tla/LostUpdate.tla specs/tla/LostUpdate.cfg" \
                "Test.tla Test.cfg"; do
      set -- $pair
      java -jar ./tla2tools.jar tlc2.TLC "./$1" -config "./$2" -workers auto || exit 1
    done
```

## Scope and limitations

The models are deliberately small and bounded: `StudentCrm` uses 2
tenants, 2 requests, 2 students, 1 class, and `MaxSeats = 2`;
`LostUpdate` uses 2 tenants, 1 student, and 2 admins. They verify
safety invariants under arbitrary interleavings of the modeled actions,
but do **not** model enrollment dates/session windows, archived or
cancelled sections, student field validation, bookings, withdrawal, or
client retries (the `StudentCrm` handlers make at most one attempt per
request; only `LostUpdate` models a retry after a conflict). A passing
run is evidence the modeled invariants hold for the modeled interleavings —
not a proof of the full implementation.

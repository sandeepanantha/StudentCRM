# PR Decomposition Assistant

## What it does

The PR Decomposition Assistant takes **one breaking database migration**
(e.g. renaming a column, adding a `NOT NULL` column, dropping a table)
and splits it into **three stacked, draft pull requests** that follow the
**Expand-and-Contract** pattern — so the change can be deployed safely
in steps instead of landing one change that breaks existing rows or
deployed code.

```
main ──► pr-decomposition/<slug>/expand ──► …/migrate ──► …/contract
  PR 1          PR 2            PR 3
  Expand        Migrate         Contract
```

| Stage | Branch (base) | What lands |
|---|---|---|
| **1. Expand** | `pr-decomposition/<slug>/expand` ← `main` | Additive only: a nullable successor column (or a backfill for NOT-NULL tightening). Old code and rows keep working. |
| **2. Migrate** | `…/migrate` ← `expand` | Backfill the successor from the old column; application dual-writes and switches reads to the successor. |
| **3. Contract** | `…/contract` ← `migrate` | Drop the old column/table; enforce `NOT NULL` on the successor. Only safe after Migrate is deployed and verified. |

Merge bottom-up: expand first, then migrate, then contract. Contract is
only merged once Migrate has shipped and the backfill is verified.

Generated changesets are **new files** — applied history is never
modified (repo rule: [`Backend/docs/liquibase.md`](../Backend/docs/liquibase.md)).
All generated PRs are **drafts** and require human review.

## How it works

```
migration file ──► analyzer ──► planner ──► generator ──► GitHub
                   (detect)     (3 stages)   (XML + PR text) (push + draft PRs)
```

1. **Analyzer** (`tools/pr-decomposition/pr_decomposition/analyzer.py`)
   parses a Liquibase `.xml` changelog or a raw `.sql` file and flags
   breaking operations.
2. **Planner** (`planner.py`) builds a 3-stage `Plan` with stacked
   branches. Without `--all` it plans the first breaking change; with
   `--all` it builds one stack per change.
3. **Generator** (`generator.py`) renders one Liquibase changeset per
   stage (expand = nullable add / backfill, migrate = backfill SQL,
   contract = drop old + `addNotNullConstraint`) and a PR body with a
   checklist, risks, and merge-order notes.
4. **GitHub client** (`github_client.py`) creates branches, commits,
   pushes, and opens draft PRs — via the `gh` CLI when available, with a
   REST fallback (REST cannot create draft PRs, so it warns and opens a
   regular PR). In dry-run mode it does nothing at all.

## What counts as breaking

**Liquibase** — `renameColumn`, `dropColumn`, `dropTable`,
`addColumn` with `nullable="false"` and no default,
`addNotNullConstraint`, `modifyColumn` to `NOT NULL`,
`dropForeignKeyConstraint` / `dropPrimaryKey` / `dropUniqueConstraint`.

**Raw SQL** — `DROP TABLE`, `DROP COLUMN`, `RENAME`, `SET NOT NULL`.

Safe changes (e.g. `createTable`, `createIndex`, nullable
`addColumn`) are ignored.

## Quick start (local, dry-run)

Requires Python 3.11+. No third-party dependencies.

```bash
PYTHONPATH=tools/pr-decomposition python -m pr_decomposition.cli \
  --migration Backend/StudentCrm.Infrastructure/Database/changelog.xml --dry-run
```

A dry run writes, under `--output-dir` (default `pr-decomposition-output`):

```
<slug>/
  plan.json          # the full 3-stage plan, machine-readable
  expand.xml         # generated Expand changeset
  migrate.xml        # generated Migrate changeset
  contract.xml       # generated Contract changeset
  pr-expand.md       # PR body for stage 1
  pr-migrate.md      # PR body for stage 2
  pr-contract.md     # PR body for stage 3
```

No branches are created and no PRs are opened. Inspect the plan first —
this is the intended workflow for every run.

## CLI reference

```
python -m pr_decomposition.cli --migration <path> [options]

--migration       Liquibase .xml or raw .sql file (required)
--repo            owner/repo — required for --apply
--base-branch     branch the expand stage stacks on (default: main)
--slug            override the branch slug (single change only)
--output-dir      where dry-run artifacts are written (default: pr-decomposition-output)
--author          changeset author (default: pr-decomposition)
--all             plan every breaking change found, not just the first
--dry-run         default; write artifacts only, touch no git state
--apply           push branches and open three draft PRs
```

### Apply mode

```bash
export GH_TOKEN=<token>   # or: install the gh CLI and `gh auth login`

PYTHONPATH=tools/pr-decomposition python -m pr_decomposition.cli \
  --migration <path> --apply --repo owner/repo
```

For each stage, in order, it: checks out a new branch from the
previous stage, writes the generated changeset, commits, pushes, and
opens a draft PR. It never force-pushes and never touches `main`.

## GitHub Action

`.github/workflows/pr-decomposition.yml` runs the same CLI as a
`workflow_dispatch` job (dry-run by default, `apply: true` to push and
open draft PRs). Artifacts contain the generated plan.

**Trigger it:** Actions tab → *PR Decomposition Assistant* → **Run
workflow**, with:

| Input | Default | Notes |
|---|---|---|
| `migration_path` | `Backend/StudentCrm.Infrastructure/Database/changelog.xml` | `.xml` or `.sql` |
| `base_branch` | `main` | Expand stage stacks on this |
| `slug` | *(empty)* | Override slug for a single change |
| `apply` | `false` | `true` pushes branches and opens draft PRs |

```yaml
# equivalent manual invocation, if you wire it up yourself:
on:
  workflow_dispatch:
    inputs:
      migration_path: { default: "Backend/StudentCrm.Infrastructure/Database/changelog.xml" }
      apply: { type: boolean, default: false }
```

Permissions: `contents: write`, `pull-requests: write`. The workflow
uses the built-in `GITHUB_TOKEN` (mapped to both `GITHUB_TOKEN` and
`GH_TOKEN`); `gh` is used for draft PRs when available.

## Example: the real `tenant_id` change

The repo's own changelog contains seven NOT-NULL tightenings
(`modifyColumn … tenant_id → NOT NULL` on `students`, `instructors`,
etc.). A dry run against it plans:

```
add-not-null-constraint-students-tenant-id:
  …/expand → …/migrate → …/contract
```

- **Expand:** backfill NULL `tenant_id` values with `'bootstrap'`
  (no constraint change yet).
- **Migrate:** dual-write / switch reads.
- **Contract:** `addNotNullConstraint` on `tenant_id`.

## Using it as a library

```python
from pr_decomposition import analyze, plan_for
from pr_decomposition.generator import render_expand_changeset, render_pr_body

changes = analyze("Backend/StudentCrm.Infrastructure/Database/changelog.xml")
plan = plan_for(changes[0], base_branch="main")
print(plan.branch_names())          # ['…/expand', '…/migrate', '…/contract']
print(render_expand_changeset(plan.change))
```

## Safety notes

- **Dry-run first, always.** Review `plan.json` and the generated
  changesets before `--apply`. Generated output is a starting point —
  human review is required before anything is merged.
- **Drop-only changes** get a placeholder successor name
  (`<old>_v2`); rename it before applying.
- **Draft PRs only.** `gh` creates drafts; the REST fallback opens a
  regular PR and prints a warning — convert it to draft by hand.
- **No force-push, no direct pushes to `main`, no edits to applied
  changesets.**

## Limitations

- Generated changesets cover schema shape only; application
  dual-write/dual-read code is described in the PR body but not
  generated — that part is written by the developer.
- The analyzer is a heuristic over Liquibase tags and SQL regexes; it
  flags candidates for review, it does not prove a change is safe.
- One stack per breaking change; use `--all` for files with several.

## Tests

```bash
PYTHONPATH=tools/pr-decomposition python -m unittest discover \
  -s tools/pr-decomposition/tests -v
```

Stdlib only (`unittest`), covering detection (rename, NOT-NULL,
nullable-add-is-safe, SQL), the 3-stage stack, and changeset rendering.

## Related

- Agent definition: [`.pi/agents/pr-decomposition.md`](../.pi/agents/pr-decomposition.md)
- Migration conventions: [`Backend/docs/liquibase.md`](../Backend/docs/liquibase.md)

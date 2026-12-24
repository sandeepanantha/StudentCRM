# PR Decomposition Assistant

Inspects a breaking database migration and opens **three stacked draft
PRs** following the Expand-and-Contract pattern (Expand → Migrate →
Contract), instead of landing a single change that breaks existing rows
or deployed code.

**Full documentation:** [`docs/pr-decomposition.md`](../../docs/pr-decomposition.md)

## Quick start

```bash
# Dry-run (default): writes plan.json, generated changesets, PR bodies
PYTHONPATH=tools/pr-decomposition python -m pr_decomposition.cli \
  --migration Backend/StudentCrm.Infrastructure/Database/changelog.xml --dry-run

# Apply: push branches and open three draft PRs (requires GH_TOKEN / gh)
PYTHONPATH=tools/pr-decomposition python -m pr_decomposition.cli \
  --migration <path> --apply --repo owner/repo
```

## Layout

```
pr_decomposition/
  analyzer.py       Liquibase (.xml) + raw SQL (.sql) detection
  planner.py        3-stage stacked branch plan
  generator.py      changeset XML + PR body rendering
  github_client.py  gh CLI preferred, REST fallback (dry-run default)
  cli.py            orchestration
```

Stdlib-only Python 3.11. Tests:

```bash
PYTHONPATH=tools/pr-decomposition python -m unittest discover \
  -s tools/pr-decomposition/tests -v
```

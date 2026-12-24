"""PR Decomposition Assistant CLI.

    python -m pr_decomposition.cli --migration path/to/changelog.xml --dry-run
    python -m pr_decomposition.cli --migration path/to/changelog.xml --apply --repo owner/repo

Dry-run (default) writes plan.json + generated changesets + PR bodies to
--output-dir and touches no git state. --apply creates stacked branches,
pushes them, and opens three draft PRs (via gh, REST fallback).
"""

from __future__ import annotations

import argparse
import json
from pathlib import Path

from .analyzer import analyze
from .generator import (render_contract_changeset, render_expand_changeset,
                        render_migrate_changeset, render_plan_json, render_pr_body)
from .github_client import GitHubClient
from .planner import plan_all, plan_for


def _stage_content(stage_name: str, change, author: str) -> str:
    return {"expand": render_expand_changeset, "migrate": render_migrate_changeset,
            "contract": render_contract_changeset}[stage_name](change, author=author)


def dry_run_plans(plans, output_dir: Path, author: str) -> list[Path]:
    written: list[Path] = []
    for plan in plans:
        plan_dir = output_dir / plan.slug
        plan_dir.mkdir(parents=True, exist_ok=True)
        (plan_dir / "plan.json").write_text(
            json.dumps(render_plan_json(plan), indent=2), encoding="utf-8")
        for stage in plan.stages:
            (plan_dir / f"{stage.name}.xml").write_text(
                _stage_content(stage.name, plan.change, author), encoding="utf-8")
            (plan_dir / f"pr-{stage.name}.md").write_text(
                render_pr_body(stage, plan.change), encoding="utf-8")
            written.append(plan_dir / f"{stage.name}.xml")
    return written


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(prog="pr-decomposition")
    parser.add_argument("--migration", required=True, help="Liquibase .xml or .sql file")
    parser.add_argument("--repo", help="owner/repo (required for --apply)")
    parser.add_argument("--base-branch", default="main")
    parser.add_argument("--slug", help="Override branch slug for a single change")
    parser.add_argument("--output-dir", default="pr-decomposition-output")
    parser.add_argument("--author", default="pr-decomposition")
    parser.add_argument("--all", action="store_true",
                        help="Plan every breaking change found, not just the first")
    group = parser.add_mutually_exclusive_group()
    group.add_argument("--dry-run", action="store_true", default=True)
    group.add_argument("--apply", action="store_true", dest="apply")
    args = parser.parse_args(argv)

    changes = analyze(args.migration)
    if not changes:
        print(f"No breaking changes detected in {args.migration}.")
        return 0

    plans = (plan_all(changes, base_branch=args.base_branch) if args.all
             else [plan_for(changes[0], base_branch=args.base_branch, slug=args.slug)])
    print(f"Found {len(changes)} breaking change(s); planning {len(plans)} stack(s):")
    for plan in plans:
        print(f"  {plan.slug}: " + " -> ".join(s.branch for s in plan.stages))

    if not args.apply:
        dry_run_plans(plans, Path(args.output_dir), args.author)
        print(f"Dry run: wrote plans to {args.output_dir}/ (no branches or PRs created).")
        return 0

    if not args.repo:
        parser.error("--apply requires --repo owner/repo")
    client = GitHubClient(repo=args.repo, dry_run=False)
    for plan in plans:
        for stage in plan.stages:
            rel = f"pr-decomposition/{plan.slug}/{stage.name}.xml"
            client.create_branch_and_commit(
                stage.branch, stage.base_branch, rel,
                _stage_content(stage.name, plan.change, args.author),
                f"{stage.name}: {stage.title}")
            client.push_branch(stage.branch)
            result = client.open_draft_pr(
                stage.title, render_pr_body(stage, plan.change),
                head=stage.branch, base=stage.base_branch)
            print(f"  opened {stage.name} PR: {result.get('url')} (via {result.get('via')})")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())

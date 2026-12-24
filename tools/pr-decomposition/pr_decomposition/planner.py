"""Three-stage, stacked-branch plan for one breaking change.

Stack (each branch's parent is the previous stage, so PRs are reviewed
and merged bottom-up):

    base_branch
      └─ pr-decomposition/<slug>/expand     PR 1  Expand
           └─ pr-decomposition/<slug>/migrate   PR 2  Migrate (backfill + dual-write)
                └─ pr-decomposition/<slug>/contract  PR 3  Contract
"""

from __future__ import annotations

import re
from dataclasses import dataclass

from .analyzer import BreakingChange


def slug_for(change: BreakingChange, prefix: str | None = None) -> str:
    parts = [prefix, change.kind, change.table or "migration",
             change.old_column or change.new_column or ""]
    slug = "-".join(p for p in parts if p)
    return re.sub(r"[^a-z0-9]+", "-", slug.lower()).strip("-")


@dataclass(frozen=True)
class Stage:
    index: int
    name: str          # expand | migrate | contract
    title: str
    branch: str
    base_branch: str
    description: str


@dataclass(frozen=True)
class Plan:
    change: BreakingChange
    base_branch: str
    slug: str
    stages: tuple[Stage, Stage, Stage]

    def branch_names(self) -> list[str]:
        return [s.branch for s in self.stages]


def plan_for(change: BreakingChange, base_branch: str = "main",
             slug: str | None = None) -> Plan:
    slug = slug or slug_for(change)
    root = f"pr-decomposition/{slug}"
    target = change.new_column or change.old_column or change.table or "change"
    stages = (
        Stage(1, "expand", f"[{slug}] Expand: add {target} alongside old shape",
              f"{root}/expand", base_branch,
              "Additive only: nullable successor column / dual-read. "
              "Existing code and rows keep working."),
        Stage(2, "migrate", f"[{slug}] Migrate: backfill {target} and switch reads/writes",
              f"{root}/migrate", f"{root}/expand",
              "Backfill successor from old column, dual-write during transition, "
              "point reads at the successor."),
        Stage(3, "contract", f"[{slug}] Contract: drop old shape, enforce constraints",
              f"{root}/contract", f"{root}/migrate",
              "Drop the old column/table, make the successor NOT NULL. "
              "Only safe once migrate is deployed and verified."),
    )
    return Plan(change=change, base_branch=base_branch, slug=slug, stages=stages)


def plan_all(changes: list[BreakingChange], base_branch: str = "main",
             slug_prefix: str | None = None) -> list[Plan]:
    return [plan_for(c, base_branch=base_branch,
                     slug=slug_for(c, prefix=slug_prefix)) for c in changes]

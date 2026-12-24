"""PR Decomposition Assistant: breaking migration -> 3 stacked draft PRs."""

from .analyzer import BreakingChange, analyze, parse_liquibase, parse_sql
from .planner import Plan, Stage, plan_all, plan_for, slug_for

__all__ = ["BreakingChange", "analyze", "parse_liquibase", "parse_sql",
           "Plan", "Stage", "plan_all", "plan_for", "slug_for"]

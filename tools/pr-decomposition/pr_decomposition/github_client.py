"""Push branches and open draft PRs via `gh` (preferred) or REST API.

Dry-run is the default: no subprocesses, no network, no git mutations.
"""

from __future__ import annotations

import json
import os
import subprocess
import urllib.request
from pathlib import Path


class GitHubClient:
    def __init__(self, repo: str | None = None, token: str | None = None,
                 dry_run: bool = True):
        self.repo = repo
        self.token = token or os.environ.get("GITHUB_TOKEN") or os.environ.get("GH_TOKEN")
        self.dry_run = dry_run

    def _run(self, *args: str) -> subprocess.CompletedProcess:
        return subprocess.run(args, check=True, capture_output=True, text=True)

    def create_branch_and_commit(self, branch: str, base_branch: str,
                                 rel_path: str, content: str,
                                 commit_message: str) -> dict:
        """Checkout a new branch from base, write one file, commit it."""
        if self.dry_run:
            return {"branch": branch, "base": base_branch, "file": rel_path,
                    "dry_run": True}
        path = Path(rel_path)
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(content, encoding="utf-8")
        self._run("git", "checkout", "-b", branch, base_branch)
        self._run("git", "add", "--", rel_path)
        self._run("git", "commit", "-m", commit_message)
        return {"branch": branch, "file": rel_path}

    def push_branch(self, branch: str) -> dict:
        if self.dry_run:
            return {"branch": branch, "pushed": False, "dry_run": True}
        self._run("git", "push", "--set-upstream", "origin", branch)
        return {"branch": branch, "pushed": True}

    def open_draft_pr(self, title: str, body: str, head: str, base: str) -> dict:
        if self.dry_run:
            return {"head": head, "base": base, "title": title, "dry_run": True}
        try:
            body_file = Path(f"/tmp/{head.replace('/', '_')}-pr-body.md")
            body_file.write_text(body, encoding="utf-8")
            result = self._run("gh", "pr", "create", "--draft",
                               "--base", base, "--head", head,
                               "--title", title, "--body-file", str(body_file))
            return {"url": result.stdout.strip(), "via": "gh", "head": head, "base": base}
        except (FileNotFoundError, subprocess.CalledProcessError):
            # REST has no draft flag; open a normal PR and warn the caller.
            if not self.repo or not self.token:
                raise RuntimeError("gh unavailable and no repo/token for REST fallback")
            request = urllib.request.Request(
                f"https://api.github.com/repos/{self.repo}/pulls",
                data=json.dumps({"title": title, "body": body, "head": head,
                                 "base": base}).encode(),
                headers={"Authorization": f"Bearer {self.token}",
                         "Content-Type": "application/json"},
                method="POST")
            with urllib.request.urlopen(request) as resp:  # noqa: S310 - fixed api.github.com
                payload = json.load(resp)
            return {"url": payload.get("html_url"), "via": "rest-non-draft",
                    "warning": "REST API cannot create draft PRs; opened as regular PR",
                    "head": head, "base": base}

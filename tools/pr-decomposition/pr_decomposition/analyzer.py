"""Inspect Liquibase changelog.xml / raw .sql migrations for breaking changes.

Stdlib only. A change is *breaking* if applying it in one step can fail
existing rows, break deployed code reading/writing the old shape, or
destroy data -- i.e. it needs Expand-and-Contract decomposition:

  expand   add the new shape alongside the old one (nullable / additive)
  migrate  backfill + switch reads/writes to the new shape
  contract drop the old shape / enforce constraints on the new one
"""

from __future__ import annotations

import re
import xml.etree.ElementTree as ET
from dataclasses import dataclass
from pathlib import Path

# Strip XML namespaces (Liquibase uses a default ns) so tag matching works
# regardless of how the file declares it.
def _local(tag: str) -> str:
    return tag.split("}", 1)[-1]


@dataclass(frozen=True)
class BreakingChange:
    kind: str            # rename_column | drop_column | drop_table |
                         # add_not_null_column | add_not_null_constraint |
                         # drop_constraint | sql_drop | sql_rename | sql_not_null
    table: str | None = None
    old_column: str | None = None
    new_column: str | None = None
    column_type: str | None = None
    changeset_id: str | None = None
    detail: str = ""

    def successor_column(self) -> str | None:
        """Column the expand stage adds. Placeholder for drop-only changes."""
        if self.kind in ("add_not_null_constraint", "add_not_null_column"):
            return self.new_column or self.old_column
        if self.new_column:
            return self.new_column
        if self.old_column:
            return f"{self.old_column}_v2"
        return None


def _column_is_not_null(column_el: ET.Element) -> bool:
    for child in column_el:
        if _local(child.tag) == "constraints" and child.get("nullable") == "false":
            return True
    return False


def _column_has_default(column_el: ET.Element) -> bool:
    return any(c.get("defaultValue") or c.get("defaultValueComputed")
               for c in column_el.iter() if _local(c.tag) in ("column", "constraints"))


def _scan_change_set(change_set: ET.Element) -> list[BreakingChange]:
    cid = change_set.get("id", "")
    out: list[BreakingChange] = []
    for el in change_set:
        tag = _local(el.tag)
        if tag == "renameColumn":
            out.append(BreakingChange("rename_column", el.get("tableName"),
                                      el.get("oldColumnName"), el.get("newColumnName"),
                                      None, cid,
                                      f"renameColumn {el.get('oldColumnName')} -> {el.get('newColumnName')}"))
        elif tag == "renameTable":
            out.append(BreakingChange("rename_table", el.get("oldTableName"),
                                      None, el.get("newTableName"), None, cid,
                                      f"renameTable {el.get('oldTableName')} -> {el.get('newTableName')}"))
        elif tag == "dropColumn":
            out.append(BreakingChange("drop_column", el.get("tableName"),
                                      el.get("columnName"), None, None, cid,
                                      f"dropColumn {el.get('columnName')}"))
        elif tag == "dropTable":
            out.append(BreakingChange("drop_table", el.get("tableName"),
                                      None, None, None, cid, f"dropTable {el.get('tableName')}"))
        elif tag in ("dropForeignKeyConstraint", "dropPrimaryKey",
                     "dropUniqueConstraint"):
            out.append(BreakingChange("drop_constraint", el.get("tableName"),
                                      None, None, None, cid, f"{tag} on {el.get('tableName')}"))
        elif tag == "addNotNullConstraint":
            out.append(BreakingChange("add_not_null_constraint", el.get("tableName"),
                                      el.get("columnName"), None, None, cid,
                                      f"addNotNullConstraint {el.get('columnName')}"))
        elif tag == "addColumn":
            for col in el:
                if _local(col.tag) == "column" and _column_is_not_null(col) and not _column_has_default(col):
                    out.append(BreakingChange("add_not_null_column", el.get("tableName"),
                                              None, col.get("name"), col.get("type"), cid,
                                              f"addColumn {col.get('name')} NOT NULL without default"))
        elif tag == "modifyColumn":
            for child in el:
                if _local(child.tag) == "constraints" and child.get("nullable") == "false":
                    out.append(BreakingChange("add_not_null_constraint", el.get("tableName"),
                                              el.get("name"), None, el.get("newColumnType"), cid,
                                              f"modifyColumn {el.get('name')} -> NOT NULL"))
        elif tag == "sql":
            out.extend(_scan_sql_text("".join(el.itertext()), cid))
    return out


_SQL_PATTERNS = [
    (r"\bDROP\s+TABLE\s+(?:IF\s+EXISTS\s+)?\"?(\w+)", "sql_drop", "DROP TABLE"),
    (r"\bDROP\s+COLUMN\s+\"?(\w+)", "sql_drop", "DROP COLUMN"),
    (r"\bRENAME\s+(?:COLUMN\s+)?\"?(\w+)\s+(?:TO\s+)?\"?(\w+)", "sql_rename", "RENAME"),
    (r"\bSET\s+NOT\s+NULL\b", "sql_not_null", "SET NOT NULL"),
    (r"\bALTER\s+TABLE\s+\"?(\w+)\"?\s+DROP\b", "sql_drop", "ALTER TABLE ... DROP"),
]


def _scan_sql_text(text: str, changeset_id: str | None = None) -> list[BreakingChange]:
    out: list[BreakingChange] = []
    for pattern, kind, label in _SQL_PATTERNS:
        for m in re.finditer(pattern, text, re.IGNORECASE):
            if kind == "sql_rename":
                out.append(BreakingChange(kind, None, m.group(1), m.group(2), None,
                                          changeset_id, f"{label}: {m.group(1)} -> {m.group(2)}"))
            elif kind == "sql_not_null":
                out.append(BreakingChange(kind, None, None, None, None,
                                          changeset_id, f"{label} in SQL"))
            else:
                out.append(BreakingChange(kind, m.group(1), None, None, None,
                                          changeset_id, f"{label}: {m.group(1)}"))
    return out


def parse_liquibase(path: str | Path) -> list[BreakingChange]:
    try:
        root = ET.parse(path).getroot()
    except ET.ParseError as exc:
        raise ValueError(f"invalid changelog XML {path}: {exc}") from exc
    changes: list[BreakingChange] = []
    for el in root.iter():
        if _local(el.tag) == "changeSet":
            changes.extend(_scan_change_set(el))
    return changes


def parse_sql(path: str | Path) -> list[BreakingChange]:
    return _scan_sql_text(Path(path).read_text(encoding="utf-8", errors="replace"))


def analyze(path: str | Path) -> list[BreakingChange]:
    suffix = Path(path).suffix.lower()
    if suffix in (".xml", ".yaml", ".yml"):
        return parse_liquibase(path)
    if suffix == ".sql":
        return parse_sql(path)
    raise ValueError(f"unsupported migration file type: {path}")

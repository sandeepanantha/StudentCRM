import tempfile
import unittest
from pathlib import Path

from pr_decomposition.analyzer import analyze


def _write(text, suffix):
    fd, path = tempfile.mkstemp(suffix=suffix)
    Path(path).write_text(text, encoding="utf-8")
    return path


LIQUIBASE = """<?xml version="1.0"?><databaseChangeLog xmlns="http://www.liquibase.org/xml/ns/dbchangelog">
  <changeSet id="safe" author="dev">
    <createTable tableName="students"><column name="id" type="bigint"/></createTable>
    <addColumn tableName="students"><column name="nickname" type="varchar(50)"/></addColumn>
  </changeSet>
  <changeSet id="rename" author="dev">
    <renameColumn tableName="students" oldColumnName="email" newColumnName="email_address"/>
  </changeSet>
  <changeSet id="notnull" author="dev">
    <addColumn tableName="students"><column name="tenant_id" type="varchar(100)">
      <constraints nullable="false"/>
    </column></addColumn>
  </changeSet>
</databaseChangeLog>"""


class TestAnalyzer(unittest.TestCase):
    def test_rename_detected(self):
        kinds = [c.kind for c in analyze(_write(LIQUIBASE, ".xml"))]
        self.assertIn("rename_column", kinds)

    def test_nullable_add_column_is_safe(self):
        kinds = [c.kind for c in analyze(_write(LIQUIBASE, ".xml"))]
        self.assertEqual(kinds.count("add_not_null_column"), 1)

    def test_sql_drop_detected(self):
        changes = analyze(_write("DROP TABLE old_thing;", ".sql"))
        self.assertEqual(len(changes), 1)
        self.assertEqual(changes[0].kind, "sql_drop")

    def test_sql_set_not_null_detected(self):
        changes = analyze(_write("ALTER TABLE t ALTER COLUMN c SET NOT NULL;", ".sql"))
        self.assertEqual(len(changes), 1)


if __name__ == "__main__":
    unittest.main()

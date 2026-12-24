import unittest

from pr_decomposition.analyzer import BreakingChange
from pr_decomposition.generator import (render_contract_changeset,
                                        render_expand_changeset,
                                        render_migrate_changeset)


class TestGenerator(unittest.TestCase):
    def setUp(self):
        self.change = BreakingChange("rename_column", "students", "email",
                                     "email_address", "varchar(255)", "rename")

    def test_expand_is_nullable_add(self):
        xml = render_expand_changeset(self.change)
        self.assertIn("addColumn", xml)
        self.assertIn('nullable="true"', xml)

    def test_migrate_backfills(self):
        xml = render_migrate_changeset(self.change)
        self.assertIn("UPDATE students SET email_address = email", xml)

    def test_contract_drops_old(self):
        xml = render_contract_changeset(self.change)
        self.assertIn('dropColumn tableName="students" columnName="email"', xml)
        self.assertIn("addNotNullConstraint", xml)


if __name__ == "__main__":
    unittest.main()

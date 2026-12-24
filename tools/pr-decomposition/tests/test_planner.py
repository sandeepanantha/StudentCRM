import unittest

from pr_decomposition.analyzer import BreakingChange
from pr_decomposition.planner import plan_for


class TestPlanner(unittest.TestCase):
    def test_three_stacked_stages(self):
        plan = plan_for(BreakingChange("rename_column", "students", "email",
                                       "email_address", "varchar(255)", "rename"))
        self.assertEqual([s.name for s in plan.stages], ["expand", "migrate", "contract"])
        self.assertEqual(plan.stages[0].base_branch, "main")
        self.assertEqual(plan.stages[1].base_branch, plan.stages[0].branch)
        self.assertEqual(plan.stages[2].base_branch, plan.stages[1].branch)
        self.assertEqual(len(set(plan.branch_names())), 3)


if __name__ == "__main__":
    unittest.main()

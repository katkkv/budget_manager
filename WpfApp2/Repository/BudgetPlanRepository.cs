using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetPlannerApp.Repository
{
    class BudgetPlanRepository: IBudgetPlanRepository
    {
        public bool AddBudgetPlan(BudgetPlan budgetPlan)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                db.BudgetPlans.Add(budgetPlan);
                var result = db.SaveChanges();
                return result > 0;
            }
        }
    }
}

using BudgetPlannerApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetPlannerApp.Repository.Interface
{
    public interface IBudgetPlanRepository
    {
        bool AddBudgetPlan(BudgetPlan budgetPlan);
    }
}

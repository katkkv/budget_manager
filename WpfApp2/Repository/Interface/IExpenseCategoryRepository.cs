using System.Collections.Generic;
using BudgetPlannerApp.Model;

namespace BudgetPlannerApp.Repository.Interface
{
    internal interface IExpenseCategoryRepository
    {
        bool AddExpenseCategory(string categoryName);

        List<ExpenseCategory> GetExpenseCategoriesList();

        bool RemoveExpenseCategory(int id);

        bool IsExistCategory(string categoryName);
    }
}
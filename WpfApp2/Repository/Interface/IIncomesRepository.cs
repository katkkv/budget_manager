using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BudgetPlannerApp.Model;

namespace BudgetPlannerApp.Repository.Interface
{
    internal interface IIncomesRepository
    {
        bool AddNewIncome(Incomes income);

        List<Incomes> GetIncomes(int userId,int incomeId);

        List<Incomes> GetAllIncomes();

        bool DeleteIncomes(int incomeId, int userId);

        bool UpdateIncomesPrice(int incomeId, decimal newPrice);

        //List<Item> FilterItems(string searchText, string selectedItem, DateTime date);

        bool UpdateIncome(Incomes income);

        decimal GetTotalIncomes(int userId);

        decimal GetTotalIncomesByDate(int userId, DateTime startDate, DateTime endDate);
    }
}

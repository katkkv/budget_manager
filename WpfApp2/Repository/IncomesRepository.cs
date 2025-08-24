using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetPlannerApp.Repository
{
    internal class IncomesRepository: IIncomesRepository
    {

        public List<Incomes> GetIncomes(int userId,int income)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                //income.UserId = SessionInfo.UserId;

                var result = db.Income.Where(p => p.UserId == userId && p.IncomesListId == income).ToList();
                return result;
            }
        }

        public List<Incomes> GetAllIncomes()
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var result = db.Income.ToList();
                return result;
            }
        }

        public bool UpdateIncomesPrice(int incomeId, decimal newPrice)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var item = db.Income.FirstOrDefault(p => p.Id == incomeId);
                item.Amount = newPrice;
                db.Income.Attach(item);
                db.Entry(item).State = System.Data.Entity.EntityState.Modified;
                var result = db.SaveChanges();
                return result > 0;
            }
        }

        public bool AddNewIncome(Incomes income)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                income.UserId = SessionInfo.UserId;

                db.Income.Add(income);
                var result = db.SaveChanges();
                return result > 0;
            }
        }

        public bool DeleteIncomes(int incomeId, int userId)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var incomeToDelete = db.Income.FirstOrDefault(i => i.Id == incomeId && i.UserId == userId);
                if (incomeToDelete != null)
                {
                    db.Income.Remove(incomeToDelete);
                    var result = db.SaveChanges();
                    return result > 0;
                }
                return false;
            }
        }

        //update
        public bool UpdateIncome(Incomes income)
        {
            try
            {
                using (var db = new BudgetPlannerAppContext())
                {
                    // Retrieve the existing income from the database
                    var existingIncome = db.Income.FirstOrDefault(i => i.Id == income.Id);

                    if (existingIncome != null)
                    {
                        // Update the properties of the existing income
                        existingIncome.Description = income.Description;
                        existingIncome.Amount = income.Amount;
                        existingIncome.IncomeDate = income.IncomeDate;

                        db.SaveChanges();
                        return true;
                    }

                    return false; // Income not found
                }
            }
            catch (Exception ex)
            {
                // Handle the exception appropriately
                return false;
            }
        }


        //сумма
        public decimal GetTotalIncomes(int userId)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var userIncome = db.Income.Where(p=>p.UserId == userId).ToList();
                decimal totalIncome = userIncome.Sum(income => income.Amount);
                return totalIncome;
            }
        }

        public decimal GetTotalIncomesByDate(int userId, DateTime startDate, DateTime endDate)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var userIncome = db.Income.Where(p => p.UserId == userId && p.IncomeDate >= startDate && p.IncomeDate <= endDate).ToList();
                decimal totalIncome = userIncome.Sum(income => income.Amount);
                return totalIncome;
            }
        }
    }
}

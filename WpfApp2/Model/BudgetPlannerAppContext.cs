using System.Data.Entity;
using BudgetPlannerApp.Model;

namespace BudgetPlannerApp.Model
{
    internal class BudgetPlannerAppContext : DbContext
    {
        public BudgetPlannerAppContext() : base("BudgetPlannerAppContext")
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<BudgetPlannerAppContext>());
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Incomes> Income { get; set; }
        public DbSet<BudgetPlan> BudgetPlans { get; set; }
    }
}
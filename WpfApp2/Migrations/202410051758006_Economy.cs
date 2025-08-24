namespace BudgetPlanner.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Economy : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ExpenseCategories", "MonthlyBudget", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ExpenseCategories", "MonthlyBudget");
        }
    }
}

namespace BudgetPlanner.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updatecategory : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.ExpenseCategories", "MonthlyBudget");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ExpenseCategories", "MonthlyBudget", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}

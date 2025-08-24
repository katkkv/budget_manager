namespace BudgetPlanner.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_modelPlan : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BudgetPlans", "StartDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.BudgetPlans", "EndDate", c => c.DateTime(nullable: false));
            DropColumn("dbo.BudgetPlans", "Date");
        }
        
        public override void Down()
        {
            AddColumn("dbo.BudgetPlans", "Date", c => c.DateTime(nullable: false));
            DropColumn("dbo.BudgetPlans", "EndDate");
            DropColumn("dbo.BudgetPlans", "StartDate");
        }
    }
}

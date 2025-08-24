namespace BudgetPlanner.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserIdUpdate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Incomes", "UserId", c => c.Int(nullable: false));
            DropColumn("dbo.Incomes", "CategoryId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Incomes", "CategoryId", c => c.Int(nullable: false));
            DropColumn("dbo.Incomes", "UserId");
        }
    }
}
